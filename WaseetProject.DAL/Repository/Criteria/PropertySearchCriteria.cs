using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.DAL.Repository.Criteria
{
    public enum PropertySortOrder
    {
        Newest = 1,
        PriceLowToHigh = 2,
        PriceHighToLow = 3,
        SizeLargest = 4
    }

    public class PropertySearchCriteria
    {
        public string? Search { get; set; }
        public int? UserId { get; set; }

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

        public PropertySortOrder SortBy { get; set; } = PropertySortOrder.Newest;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
    }

    public class PagedEntities<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
    }

    public class PropertySearchResult : PagedEntities<Entities.Property>
    {
        public int PriceUnitsCount { get; set; }
    }
}
