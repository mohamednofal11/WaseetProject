namespace WaseetProject.BLL.ViewModels.PropertyViewModel
{
    public class PropertyListViewModel
    {
        public List<PropertyCardViewModel> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
        public bool HasPrevious => Page > 1;
        public bool HasNext => Page < TotalPages;

        public PropertyFilterViewModel Filter { get; set; } = new();
        public PropertyLookupsViewModel Lookups { get; set; } = new();
    }
}
