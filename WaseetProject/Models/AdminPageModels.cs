using WaseetProject.BLL.ViewModels.AdminViewModel;
using WaseetProject.BLL.ViewModels.UserViewModel;
using WaseetProject.BLL.ViewModels.PropertyViewModel;
using WaseetProject.DAL.Entities;

namespace WaseetProject.Models
{
    public sealed class AdminUsersPageViewModel
    {
        public AdminUserListViewModel List { get; set; } = new();
        public AdminUserStatsViewModel Stats { get; set; } = new();
        public string? Status { get; set; }
        public int CurrentUserId { get; set; }
    }
}

namespace WaseetProject.Models
{
    public sealed class CheckoutPageViewModel
    {
        public WaseetProject.BLL.ViewModels.PaymentViewModel.CheckoutSummaryViewModel Summary { get; set; } = new();
        public string? CardName { get; set; }
        public string? Error { get; set; }
    }

    public sealed class AdminListingsPageViewModel
    {
        public AdminPropertyListViewModel List { get; set; } = new();
        public List<PropertyType> PropertyTypes { get; set; } = new();
    }
}
