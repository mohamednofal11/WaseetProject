using WaseetProject.BLL.ViewModels.PropertyViewModel;

namespace WaseetProject.Models
{
    public sealed class HomeViewModel
    {
        public PropertyLookupsViewModel Lookups { get; set; } = new();
        public List<PropertyCardViewModel> Latest { get; set; } = new();
        public Dictionary<int, int> TypeCounts { get; set; } = new();
        public Dictionary<int, int> AreaCounts { get; set; } = new();
    }

    public sealed record MissingPageViewModel(string Title, string Message);
}
