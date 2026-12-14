using WaseetProject.BLL.ViewModels.OwnerViewModel;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.Services.Interfaces
{
    public interface IOwnerService
    {
        Task<List<Property>> GetMyPropertiesAsync(int userId, string? search, PropertyStatus? status, int? assignedAgentId = null);

        Task<Property?> GetMyPropertyAsync(int userId, int id, int? assignedAgentId = null);

        OwnerPropertyViewModel ToViewModel(Property property);

        Task<int> CreateAsync(int userId, OwnerPropertyViewModel model, List<string> imageUrls, int? assignedAgentId = null);

        Task UpdateAsync(Property property, OwnerPropertyViewModel model, List<int> removedImageIds, List<string> newImageUrls);

        Task DeleteAsync(Property property);

        Task<List<PropertyType>> GetPropertyTypesAsync();
        Task<List<Area>> GetAreasAsync();
        Task<bool> PropertyTypeExistsAsync(int id);
        Task<bool> AreaExistsAsync(int id);
    }
}
