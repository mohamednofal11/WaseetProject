using WaseetProject.BLL.ViewModels.Common;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.ViewModels.PropertyViewModel
{
    public class AdminPropertyFilterViewModel
    {
        public string? Search { get; set; }

        public PropertyStatus? Status { get; set; }
        public ListingType? ListingType { get; set; }
        public int? PropertyTypeId { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class AdminPropertyListViewModel : PagedResultViewModel<AdminPropertyListItemViewModel>
    {
        public AdminPropertyFilterViewModel Filter { get; set; } = new();

        public Dictionary<PropertyStatus, int> StatusCounts { get; set; } = new();
    }
}
