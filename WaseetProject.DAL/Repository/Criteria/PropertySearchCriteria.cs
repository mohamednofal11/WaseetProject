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

    // شروط البحث في العقارات المتاحة للعامة
    // القوائم الفاضية = من غير فلتر، وBedrooms / Bathrooms القيمة 4 معناها "4 فأكتر"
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

    // صفحة نتائج (العناصر + العدد الكلي قبل الـ paging)
    public class PagedEntities<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
    }

    public class PropertySearchResult : PagedEntities<Entities.Property>
    {
        // عدد وحدات السعر المختلفة في النتيجة (بيع = وحدة، وكل فترة إيجار وحدة)
        // لو أكتر من 1 ترتيب السعر مش منطقي والـ Service بيرجع للأحدث
        public int PriceUnitsCount { get; set; }
    }
}
