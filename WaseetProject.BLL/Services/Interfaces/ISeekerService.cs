using WaseetProject.BLL.ViewModels.PropertyViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    public interface ISeekerService
    {
        Task<PropertyListViewModel> SearchAsync(PropertyFilterViewModel filter, int? userId);

        Task<PropertyDetailsViewModel?> GetDetailsAsync(int id, int? userId);

        Task<List<PropertyCardViewModel>> GetFavoritesAsync(int userId);

        Task<bool?> ToggleFavoriteAsync(int userId, int propertyId);

        Task<List<PropertyCardViewModel>> GetLatestAsync(int count, int? userId);
        Task<Dictionary<int, int>> CountByTypeAsync();
        Task<Dictionary<int, int>> CountByAreaAsync();
    }
}
