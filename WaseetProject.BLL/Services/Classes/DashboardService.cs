using WaseetProject.BLL.Common;
using WaseetProject.BLL.Mapping;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.DashboardViewModel;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.DAL.Repository.Criteria;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.BLL.Services.Classes
{
    public class DashboardService : IDashboardService
    {
        private const int RecentCount = 5;
        private const int LatestPendingCount = 3;

        private readonly IPropertyRepository properties;
        private readonly IUserRepository users;
        private readonly ICompanyRepository companies;

        public DashboardService(IPropertyRepository _properties, IUserRepository _users, ICompanyRepository _companies)
        {
            properties = _properties;
            users = _users;
            companies = _companies;
        }

        public async Task<AccountDashboardViewModel> GetAccountDashboardAsync(int userId, CancellationToken ct = default)
        {
            var counts = await properties.GetStatusCountsByUserAsync(userId, ct);
            var recent = await properties.GetByUserAsync(userId, null, null, 1, RecentCount, ct);

            return new AccountDashboardViewModel
            {
                TotalProperties = counts.Values.Sum(),
                TotalViews = await properties.GetTotalViewsByUserAsync(userId, ct),
                StatusCounts = counts,
                RecentProperties = recent.Items.Select(PropertyMapper.ToMy).ToList(),
            };
        }

        public async Task<ServiceResult<AdminDashboardViewModel>> GetAdminDashboardAsync(int adminId, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync<AdminDashboardViewModel>(users, adminId, ct);
            if (denied is not null) return denied;

            var counts = await properties.GetStatusCountsAsync(ct);
            var latest = await properties.GetAdminListAsync(new PropertyAdminCriteria
            {
                Status = PropertyStatus.Pending,
                Page = 1,
                PageSize = LatestPendingCount,
            }, ct);

            return ServiceResult<AdminDashboardViewModel>.Ok(new AdminDashboardViewModel
            {
                PendingPropertiesCount = counts.GetValueOrDefault(PropertyStatus.Pending),
                TotalPropertiesCount = counts.Values.Sum(),
                TotalUsersCount = await users.CountAsync(null, ct),
                ActiveUsersCount = await users.CountAsync(true, ct),
                TotalCompaniesCount = await companies.CountAsync(null, ct),
                PendingCompaniesCount = await companies.CountAsync(false, ct),
                LatestPendingProperties = latest.Items.Select(PropertyMapper.ToAdminItem).ToList(),
            });
        }
    }
}
