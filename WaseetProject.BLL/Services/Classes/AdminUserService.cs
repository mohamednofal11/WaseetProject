using Microsoft.Extensions.Logging;
using WaseetProject.BLL.Common;
using WaseetProject.BLL.Mapping;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.AdminViewModel;
using WaseetProject.BLL.ViewModels.PropertyViewModel;
using WaseetProject.BLL.ViewModels.UserViewModel;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Repository.Criteria;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.BLL.Services.Classes
{
    public class AdminUserService : IAdminUserService
    {
        private const int MaxPageSize = 100;
        private const int DetailsPropertiesLimit = 100;
        private const string ProfileUrl = "/Account/Profile";

        private readonly IUserRepository users;
        private readonly IRoleRepository roles;
        private readonly IPropertyRepository properties;
        private readonly IAdminRepository admin;
        private readonly INotificationService notifications;
        private readonly IEmailSender email;
        private readonly ILogger<AdminUserService> logger;

        public AdminUserService(IUserRepository _users, IRoleRepository _roles, IPropertyRepository _properties,
            IAdminRepository _admin, INotificationService _notifications, IEmailSender _email, ILogger<AdminUserService> _logger)
        {
            users = _users;
            roles = _roles;
            properties = _properties;
            admin = _admin;
            notifications = _notifications;
            email = _email;
            logger = _logger;
        }

        public async Task<ServiceResult<AdminUserListViewModel>> GetUsersAsync(int adminId, AdminUserFilterViewModel filter, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync<AdminUserListViewModel>(users, adminId, ct);
            if (denied is not null) return denied;

            var f = new AdminUserFilterViewModel
            {
                Search = InputNormalizer.NullIfBlank(filter.Search),
                RoleId = filter.RoleId,
                IsActive = filter.IsActive,
                IsVerified = filter.IsVerified,
                IsBanned = filter.IsBanned,
                Page = Math.Max(1, filter.Page),
                PageSize = Math.Clamp(filter.PageSize, 1, MaxPageSize),
            };

            var page = await users.GetAdminListAsync(new UserListCriteria
            {
                Search = f.Search,
                RoleId = f.RoleId,
                IsActive = f.IsActive,
                IsVerified = f.IsVerified,
                IsBanned = f.IsBanned,
                Page = f.Page,
                PageSize = f.PageSize,
            }, ct);

            var allRoles = await roles.GetAllAsync(false, ct);

            return ServiceResult<AdminUserListViewModel>.Ok(new AdminUserListViewModel
            {
                Items = page.Items.Select(UserMapper.ToAdminListItem).ToList(),
                TotalCount = page.TotalCount,
                Page = f.Page,
                PageSize = f.PageSize,
                Filter = f,
                Roles = allRoles.OrderBy(r => r.Id).Select(r => new LookupViewModel { Id = r.Id, Name = r.Name }).ToList(),
            });
        }

        public async Task<ServiceResult<AdminUserDetailsViewModel>> GetDetailsAsync(int adminId, int userId, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync<AdminUserDetailsViewModel>(users, adminId, ct);
            if (denied is not null) return denied;

            var user = await users.GetByIdWithDetailsAsync(userId, ct);
            if (user is null)
                return ServiceResult<AdminUserDetailsViewModel>.Fail(ServiceErrorKind.NotFound, "الحساب غير موجود.");

            var owned = await properties.GetByUserAsync(userId, null, null, 1, DetailsPropertiesLimit, ct);
            return ServiceResult<AdminUserDetailsViewModel>.Ok(
                UserMapper.ToAdminDetails(user, owned.Items.Select(PropertyMapper.ToMy).ToList()));
        }

        public async Task<ServiceResult> SetActiveAsync(int adminId, ChangeUserActiveViewModel model, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync(users, adminId, ct);
            if (denied is not null) return denied;

            var user = await users.GetByIdWithDetailsAsync(model.UserId, ct);
            if (user is null)
                return ServiceResult.Fail(ServiceErrorKind.NotFound, "الحساب غير موجود.");

            if (user.IsActive != model.ExpectedIsActive)
                return ServiceResult.Fail(ServiceErrorKind.Conflict, "تغيّرت حالة الحساب. أعد تحميل الصفحة قبل التأكيد.");

            if (user.IsActive == model.IsActive)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "الحساب بالفعل بهذه الحالة.");

            if (!model.IsActive)
            {
                if (user.Id == adminId)
                    return ServiceResult.Fail(ServiceErrorKind.Validation, "لا يمكنك إيقاف حسابك الحالي.");
                if (user.Role.Name == RoleNames.Admin)
                    return ServiceResult.Fail(ServiceErrorKind.Validation, "لا يمكن إيقاف حساب أدمن من هنا.");
            }

            user.IsActive = model.IsActive;
            await users.CompleteAsync();
            return ServiceResult.Ok();
        }

        public async Task<ServiceResult> SetVerificationAsync(int adminId, ChangeUserVerificationViewModel model, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync(users, adminId, ct);
            if (denied is not null) return denied;

            if (!model.IsVerified && string.IsNullOrWhiteSpace(model.Reason))
                return ServiceResult.Fail(ServiceErrorKind.Validation, "سبب الرفض مطلوب.");

            var user = await users.GetByIdWithDetailsAsync(model.UserId, ct);
            if (user is null)
                return ServiceResult.Fail(ServiceErrorKind.NotFound, "الحساب غير موجود.");

            if (user.Role.Name is RoleNames.Seeker or RoleNames.Admin)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "التوثيق للمعلنين فقط (مالك / سمسار / مكتب / موظف).");

            if (user.IsVerified != model.IsVerified)
            {
                user.IsVerified = model.IsVerified;
                await users.CompleteAsync();
            }

            if (model.IsVerified)
                await notifications.CreateAsync(user.Id, NotificationTypes.VerificationApproved,
                    "تم توثيق حسابك", "حسابك بقى موثّق، وعلامة التوثيق هتظهر جنب اسمك في إعلاناتك.", ProfileUrl, ct);
            else
                await notifications.CreateAsync(user.Id, NotificationTypes.VerificationRejected,
                    "تم رفض طلب التوثيق", $"السبب: {model.Reason!.Trim()}", ProfileUrl, ct);

            return ServiceResult.Ok();
        }

        public async Task<AdminUserStatsViewModel> GetStatsAsync(CancellationToken ct = default)
        {
            var byRole = await admin.CountUsersByRoleAsync(ct);
            int Of(string role) => byRole.TryGetValue(role, out var c) ? c : 0;

            return new AdminUserStatsViewModel
            {
                Total = byRole.Values.Sum(),
                Seekers = Of(RoleNames.Seeker),
                Owners = Of(RoleNames.Owner),
                Brokers = Of(RoleNames.Broker),
                Agencies = Of(RoleNames.Agency),
                Agents = Of(RoleNames.Agent),
                Admins = Of(RoleNames.Admin),
                Banned = await admin.CountBannedAsync(ct),
            };
        }

        public async Task<ServiceResult> BanAsync(int adminId, BanUserViewModel model, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync(users, adminId, ct);
            if (denied is not null) return denied;

            var reason = model.Reason?.Trim() ?? string.Empty;
            if (reason.Length == 0)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "سبب الإيقاف مطلوب.");
            if (reason.Length > 500)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "السبب لا يزيد عن 500 حرف.");

            var user = await users.GetByIdWithDetailsAsync(model.UserId, ct);
            if (user is null)
                return ServiceResult.Fail(ServiceErrorKind.NotFound, "الحساب غير موجود.");

            if (user.Id == adminId)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "لا يمكنك إيقاف حسابك.");
            if (user.Role.Name == RoleNames.Admin)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "لا يمكن إيقاف حساب أدمن.");
            if (user.IsBanned)
                return ServiceResult.Fail(ServiceErrorKind.Conflict, "الحساب موقوف بالفعل.");

            user.IsBanned = true;
            user.BanReason = reason;
            user.BannedAt = DateTime.Now;
            user.BannedByUserId = adminId;
            await users.CompleteAsync();

            await notifications.CreateAsync(user.Id, NotificationTypes.AccountBanned,
                "تم إيقاف حسابك", $"السبب: {reason}", null, ct);
            await SendEmailSafeAsync(user.Email, "تم إيقاف حسابك على وسيط",
                $"مرحبًا {user.FullName}،\n\nتم إيقاف حسابك على وسيط.\nالسبب: {reason}\n\nلو شايف إن ده حصل بالغلط تواصل مع إدارة وسيط.", ct);

            return ServiceResult.Ok();
        }

        public async Task<ServiceResult> UnbanAsync(int adminId, int userId, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync(users, adminId, ct);
            if (denied is not null) return denied;

            var user = await users.GetByIdWithDetailsAsync(userId, ct);
            if (user is null)
                return ServiceResult.Fail(ServiceErrorKind.NotFound, "الحساب غير موجود.");
            if (!user.IsBanned)
                return ServiceResult.Fail(ServiceErrorKind.Conflict, "الحساب غير موقوف.");

            user.IsBanned = false;
            user.BanReason = null;
            user.BannedAt = null;
            user.BannedByUserId = null;
            await users.CompleteAsync();

            await notifications.CreateAsync(user.Id, NotificationTypes.AccountUnbanned,
                "تم إلغاء إيقاف حسابك", "تقدر تستخدم حسابك على وسيط تاني بشكل طبيعي.", ProfileUrl, ct);
            await SendEmailSafeAsync(user.Email, "تم إلغاء إيقاف حسابك على وسيط",
                $"مرحبًا {user.FullName}،\n\nتم إلغاء إيقاف حسابك، وتقدر تسجّل دخولك من جديد.", ct);

            return ServiceResult.Ok();
        }

        private async Task SendEmailSafeAsync(string to, string subject, string body, CancellationToken ct)
        {
            try
            {
                await email.SendAsync(to, subject, body, ct);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "تعذر إرسال بريد إيقاف/إلغاء إيقاف الحساب.");
            }
        }
    }
}
