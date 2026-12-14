using WaseetProject.BLL.Common;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.AdminViewModel;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.BLL.Services.Classes
{
    public class AdminPanelService : IAdminPanelService
    {
        private const int ListLimit = 200;
        private const string MyPropertiesUrl = "/Owner";

        private readonly IAdminRepository admin;
        private readonly IPropertyRepository properties;
        private readonly IUserRepository users;
        private readonly ICompanyRepository companies;
        private readonly INotificationService notifications;

        public AdminPanelService(IAdminRepository _admin, IPropertyRepository _properties, IUserRepository _users,
            ICompanyRepository _companies, INotificationService _notifications)
        {
            admin = _admin;
            properties = _properties;
            users = _users;
            companies = _companies;
            notifications = _notifications;
        }

        public async Task<AdminDashboardViewModel> GetDashboardAsync(CancellationToken ct = default)
        {
            var byRole = await admin.CountUsersByRoleAsync(ct);
            var byStatus = await properties.GetStatusCountsAsync(ct);
            var (paidCount, paidTotal) = await admin.GetPaidTotalsAsync(ct);

            return new AdminDashboardViewModel
            {
                TotalUsers = byRole.Values.Sum(),
                UsersByRole = byRole,
                BannedUsers = await admin.CountBannedAsync(ct),
                ListingsByStatus = byStatus,
                TotalListings = byStatus.Values.Sum(),
                PendingListings = await admin.CountPendingListingsAsync(ct),
                PendingEdits = await admin.CountPendingEditsAsync(ct),
                VerificationRequests = await admin.CountVerificationRequestsAsync(ct),
                OpenReports = await admin.CountOpenReportsAsync(ct),
                Companies = await admin.CountCompaniesAsync(null, ct),
                PaidCount = paidCount,
                PaidTotal = paidTotal,
                PlatformProfit = await admin.GetPlatformProfitAsync(ct),
            };
        }

        public async Task<AdminSidebarCounts> GetSidebarCountsAsync(int adminId, CancellationToken ct = default)
        {
            return new AdminSidebarCounts
            {
                PendingListings = await admin.CountPendingListingsAsync(ct),
                PendingEdits = await admin.CountPendingEditsAsync(ct),
                VerificationRequests = await admin.CountVerificationRequestsAsync(ct),
                OpenReports = await admin.CountOpenReportsAsync(ct),
                PendingCompanies = await admin.CountCompaniesAsync(false, ct),
                NewContactMessages = await admin.CountNewContactMessagesAsync(ct),
                UnreadNotifications = await notifications.GetUnreadCountAsync(adminId, ct),
            };
        }

        public async Task<List<PendingEditItemViewModel>> GetPendingEditsAsync(CancellationToken ct = default)
        {
            var items = await admin.GetPendingEditsAsync(ListLimit, ct);
            return items.Select(p => new PendingEditItemViewModel
            {
                Id = p.Id,
                Title = p.Title,
                AdvertiserName = p.User?.FullName ?? "غير معروف",
                TypeName = p.PropertyType?.Name ?? "-",
                AreaName = p.Area?.Name ?? "-",
                Price = p.Price,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
            }).ToList();
        }

        public async Task<ServiceResult> ReviewEditAsync(int adminId, int propertyId, bool approve, string? reason, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync(users, adminId, ct);
            if (denied is not null) return denied;

            reason = InputNormalizer.NullIfBlank(reason);
            if (!approve && reason is null)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "سبب الرفض مطلوب.");
            if (reason is { Length: > 500 })
                return ServiceResult.Fail(ServiceErrorKind.Validation, "السبب لا يزيد عن 500 حرف.");

            var property = await properties.GetById(propertyId, ct);
            if (property is null)
                return ServiceResult.Fail(ServiceErrorKind.NotFound, "الإعلان غير موجود.");
            if (property.Status != PropertyStatus.Pending)
                return ServiceResult.Fail(ServiceErrorKind.Conflict, "الإعلان مش في انتظار المراجعة.");

            property.Status = approve ? PropertyStatus.Available : PropertyStatus.Rejected;
            if (!approve) property.IsFeatured = false;
            await properties.CompleteAsync();

            if (approve)
                await notifications.CreateAsync(property.UserId, NotificationTypes.EditApproved,
                    "تمت الموافقة على تعديلاتك", $"تعديلات إعلان «{property.Title}» اتنشرت.", MyPropertiesUrl, ct);
            else
                await notifications.CreateAsync(property.UserId, NotificationTypes.EditRejected,
                    "تم رفض تعديلاتك", $"تعديلات إعلان «{property.Title}» اترفضت. السبب: {reason}", MyPropertiesUrl, ct);

            return ServiceResult.Ok();
        }

        public async Task<List<VerificationRequestItemViewModel>> GetVerificationRequestsAsync(CancellationToken ct = default)
        {
            var items = await admin.GetVerificationRequestsAsync(ListLimit, ct);
            return items.Select(u => new VerificationRequestItemViewModel
            {
                UserId = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone,
                RoleName = u.Role.Name,
                CompanyName = u.BrokerProfile?.Company?.Name,
                CreatedAt = u.CreatedAt,
            }).ToList();
        }

        public async Task<List<AdminCompanyItemViewModel>> GetCompaniesAsync(string? search, CancellationToken ct = default)
        {
            var rows = await admin.GetCompaniesAsync(InputNormalizer.NullIfBlank(search), ct);
            return rows.Select(r => new AdminCompanyItemViewModel
            {
                Id = r.Id,
                Name = r.Name,
                Phone = r.Phone,
                Address = r.Address,
                IsApproved = r.IsApproved,
                OwnerUserId = r.OwnerUserId,
                OwnerName = r.OwnerName,
                OwnerEmail = r.OwnerEmail,
                AgentsCount = r.AgentsCount,
                ListingsCount = r.ListingsCount,
            }).ToList();
        }

        public async Task<ServiceResult> SetCompanyActiveAsync(int adminId, int companyId, bool active, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync(users, adminId, ct);
            if (denied is not null) return denied;

            var company = await companies.GetByIdAsync(companyId, ct);
            if (company is null)
                return ServiceResult.Fail(ServiceErrorKind.NotFound, "المكتب غير موجود.");
            if (company.IsApproved == active)
                return ServiceResult.Fail(ServiceErrorKind.Conflict, active ? "المكتب مفعّل بالفعل." : "المكتب موقوف بالفعل.");

            company.IsApproved = active;
            await companies.CompleteAsync();

            var row = (await admin.GetCompaniesAsync(null, ct)).FirstOrDefault(c => c.Id == companyId);
            if (row?.OwnerUserId is int ownerId)
                await notifications.CreateAsync(ownerId, NotificationTypes.General,
                    active ? "تم تفعيل مكتبك" : "تم إيقاف مكتبك",
                    active ? $"مكتب «{company.Name}» بقى مفعّل على وسيط." : $"مكتب «{company.Name}» اتوقف من الإدارة. تواصل معانا لو محتاج تفاصيل.",
                    "/Company/Edit", ct);

            return ServiceResult.Ok();
        }
    }
}
