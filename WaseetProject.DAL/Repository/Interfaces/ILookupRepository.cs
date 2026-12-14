using WaseetProject.DAL.Entities;

namespace WaseetProject.DAL.Repository.Interfaces
{
    public interface ILookupRepository
    {
        Task<List<PropertyCategory>> GetCategoriesAsync(CancellationToken ct = default);
        Task<List<PropertyType>> GetPropertyTypesAsync(CancellationToken ct = default);
        Task<List<Area>> GetActiveAreasAsync(CancellationToken ct = default);
        Task<bool> PropertyTypeExistsAsync(int id, CancellationToken ct = default);
        Task<bool> ActiveAreaExistsAsync(int id, CancellationToken ct = default);
    }
}
