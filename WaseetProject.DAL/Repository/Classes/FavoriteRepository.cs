using Microsoft.EntityFrameworkCore;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.DAL.Repository.Classes
{
    public class FavoriteRepository : IFavoriteRepository
    {
        private readonly WaseetDbContext dbContext;

        public FavoriteRepository(WaseetDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public Task<bool> ExistsAsync(int userId, int propertyId, CancellationToken ct = default)
        {
            return dbContext.Favorites.AnyAsync(f => f.UserId == userId && f.PropertyId == propertyId, ct);
        }

        public void Add(Favorite favorite)
        {
            dbContext.Favorites.Add(favorite);
        }

        public async Task<bool> RemoveAsync(int userId, int propertyId, CancellationToken ct = default)
        {
            var favorite = await dbContext.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.PropertyId == propertyId, ct);
            if (favorite is null) return false;
            dbContext.Favorites.Remove(favorite);
            return true;
        }

        public async Task<HashSet<int>> GetPropertyIdsAsync(int userId, CancellationToken ct = default)
        {
            var ids = await dbContext.Favorites.AsNoTracking()
                .Where(f => f.UserId == userId)
                .Select(f => f.PropertyId)
                .ToListAsync(ct);
            return ids.ToHashSet();
        }

        public Task<int> CountAsync(int userId, CancellationToken ct = default)
        {
            return dbContext.Favorites.CountAsync(f => f.UserId == userId, ct);
        }

        public Task<List<Property>> GetPublicFavoritePropertiesAsync(int userId, CancellationToken ct = default)
        {
            return dbContext.Properties.AsNoTracking()
                .Include(p => p.PropertyType).ThenInclude(t => t.PropertyCategory)
                .Include(p => p.Area)
                .Include(p => p.User).ThenInclude(u => u.BrokerProfile).ThenInclude(b => b.Company)
                .Include(p => p.propertyImages)
                .Where(p => p.favorites.Any(f => f.UserId == userId)
                            && p.Status == PropertyStatus.Available
                            && p.User.IsActive && !p.User.IsBanned
                            && p.Area.IsActive)
                .OrderByDescending(p => p.favorites.Where(f => f.UserId == userId).Max(f => (DateTime?)f.CreatedAt))
                .ToListAsync(ct);
        }

        public Task<int> CompleteAsync()
        {
            return dbContext.SaveChangesAsync();
        }
    }
}