using WaseetProject.BLL.Common;
using WaseetProject.BLL.Mapping;
using WaseetProject.BLL.Services.Interfaces;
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

        private readonly IUserRepository users;
        private readonly IRoleRepository roles;
        private readonly IPropertyRepository properties;

        public AdminUserService(IUserRepository _users, IRoleRepository _roles, IPropertyRepository _properties)
        {
            users = _users;
            roles = _roles;
            properties = _properties;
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
                Page = Math.Max(1, filter.Page),
                PageSize = Math.Clamp(filter.PageSize, 1, MaxPageSize),
            };

            var page = await users.GetAdminListAsync(new UserListCriteria
            {
                Search = f.Search,
                RoleId = f.RoleId,
                IsActive = f.IsActive,
                IsVerified = f.IsVerified,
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
            return ServiceResult.Ok();
        }
    }
}
