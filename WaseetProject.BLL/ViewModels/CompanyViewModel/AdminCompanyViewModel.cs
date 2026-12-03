using System.ComponentModel.DataAnnotations;
using WaseetProject.BLL.ViewModels.Common;

namespace WaseetProject.BLL.ViewModels.CompanyViewModel
{
    public class AdminCompanyListItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? LogoUrl { get; set; }
        public bool IsApproved { get; set; }

        public int BrokersCount { get; set; }
    }

    public class AdminCompanyFilterViewModel
    {
        public string? Search { get; set; }

        // null = الكل، true = معتمد، false = لسه مش معتمد
        public bool? IsApproved { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class AdminCompanyListViewModel : PagedResultViewModel<AdminCompanyListItemViewModel>
    {
        public AdminCompanyFilterViewModel Filter { get; set; } = new();
    }

    public class ChangeCompanyApprovalViewModel
    {
        [Required, Range(1, int.MaxValue)]
        public int CompanyId { get; set; }

        [Required]
        public bool IsApproved { get; set; }
    }
}
