using Microsoft.EntityFrameworkCore;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.DAL.Repository.Classes
{
    public class LookupRepository : ILookupRepository
    {
        private readonly WaseetDbContext dbContext;

        public LookupRepository(WaseetDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public Task<List<PropertyCategory>> GetCategoriesAsync(CancellationToken ct = default)
        {
            return dbContext.PropertyCategories.AsNoTracking()
                .OrderBy(c => c.SortOrder).ThenBy(c => c.Id)
                .ToListAsync(ct);
        }

        public Task<List<PropertyType>> GetPropertyTypesAsync(CancellationToken ct = default)
        {
            return dbContext.PropertyTypes.AsNoTracking()
                .OrderBy(t => t.CategoryId).ThenBy(t => t.Id)
                .ToListAsync(ct);
        }

        public Task<List<Area>> GetActiveAreasAsync(CancellationToken ct = default)
        {
            return dbContext.Areas.AsNoTracking()
                .Where(a => a.IsActive)
                .OrderBy(a => a.Name)
                .ToListAsync(ct);
        }

        public Task<bool> PropertyTypeExistsAsync(int id, CancellationToken ct = default)
        {
            return dbContext.PropertyTypes.AnyAsync(t => t.Id == id, ct);
        }

        public Task<bool> ActiveAreaExistsAsync(int id, CancellationToken ct = default)
        {
            return dbContext.Areas.AnyAsync(a => a.Id == id && a.IsActive, ct);
        }
    }
}
