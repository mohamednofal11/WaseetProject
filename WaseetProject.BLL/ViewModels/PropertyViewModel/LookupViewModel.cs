namespace WaseetProject.BLL.ViewModels.PropertyViewModel
{
    public class LookupViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }

    public class PropertyTypeLookupViewModel : LookupViewModel
    {
        public int CategoryId { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class PropertyLookupsViewModel
    {
        public List<LookupViewModel> Categories { get; set; } = new();
        public List<PropertyTypeLookupViewModel> PropertyTypes { get; set; } = new();
        public List<LookupViewModel> Areas { get; set; } = new();
    }
}
