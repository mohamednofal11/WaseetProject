using WaseetProject.BLL.ViewModels.PropertyViewModel;

namespace WaseetProject.BLL.ViewModels.FavoriteViewModel
{
    public class FavoritesListViewModel
    {
        public List<PropertyCardViewModel> Items { get; set; } = new();
        public int TotalCount { get; set; }
    }
}
