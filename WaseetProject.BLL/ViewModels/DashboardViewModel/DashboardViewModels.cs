using WaseetProject.BLL.ViewModels.PropertyViewModel;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.ViewModels.DashboardViewModel
{
    public class AccountDashboardViewModel
    {
        public int TotalProperties { get; set; }
        public int TotalViews { get; set; }

        public Dictionary<PropertyStatus, int> StatusCounts { get; set; } = new();

        public List<MyPropertyViewModel> RecentProperties { get; set; } = new();
    }

    public class AdminDashboardViewModel
    {
        public int PendingPropertiesCount { get; set; }
        public int TotalPropertiesCount { get; set; }

        public int TotalUsersCount { get; set; }
        public int ActiveUsersCount { get; set; }

        public int TotalCompaniesCount { get; set; }
        public int PendingCompaniesCount { get; set; }

        public List<AdminPropertyListItemViewModel> LatestPendingProperties { get; set; } = new();
    }
}
