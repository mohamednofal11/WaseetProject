using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.ViewModels.PropertyViewModel
{
    public class PropertyFilterViewModel
    {
        public string? Search { get; set; }

        public List<ListingType> ListingTypes { get; set; } = new();
        public List<int> CategoryIds { get; set; } = new();
        public List<int> PropertyTypeIds { get; set; } = new();
        public List<int> AreaIds { get; set; } = new();
        public List<FinishingType> FinishingTypes { get; set; } = new();
        public List<RentPeriod> RentPeriods { get; set; } = new();
        public List<int> Bedrooms { get; set; } = new();
        public List<int> Bathrooms { get; set; } = new();

        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public decimal? MinSize { get; set; }
        public decimal? MaxSize { get; set; }

        public PropertySortBy SortBy { get; set; } = PropertySortBy.Newest;

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
    }

    public enum PropertySortBy
    {
        Newest = 1,
        PriceLowToHigh = 2,
        PriceHighToLow = 3,
        SizeLargest = 4
    }
}
