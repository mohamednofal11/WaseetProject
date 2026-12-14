using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Text;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.DAL.Repository.Criteria;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.DAL.Repository.Classes
{
    public class PropertyRepository : IPropertyRepository
    {
        private readonly WaseetDbContext dbContext;

        public PropertyRepository(WaseetDbContext _dbContext)
        {
            dbContext = _dbContext;
        }
        public async Task<IEnumerable<Entities.Property>> GetAll(bool IsTracked=false, CancellationToken ct=default)
        {
            var properties = IsTracked ? dbContext.Properties: dbContext.Properties.AsNoTracking();
            return await properties.ToListAsync();
        }

        public async Task<Entities.Property?> GetById(int id, CancellationToken ct)
        {
           var property=await dbContext.Properties.FirstOrDefaultAsync(p => p.Id == id);
            return property;
        }



        public async Task<List<WaseetProject.DAL.Entities.Property>> GetAllPropByStatusAsync(PropertyStatus status)
        {
            return await dbContext.Properties
                .Where(p => p.Status == status)
                .ToListAsync();
        }
        public void Add(Entities.Property property)
        {
            dbContext.Properties.Add(property);
        }
        public void Update(Entities.Property property)
        {
            dbContext.Properties.Update(property);
        }
        public void Delete(int id)
        {
            var property= dbContext.Properties.FirstOrDefault(p => p.Id == id);
            dbContext.Properties.Remove(property);
        }
        public async Task<int> CompleteAsync()
        {
            return await dbContext.SaveChangesAsync();
        }


        private static IQueryable<Entities.Property> PublicOnly(IQueryable<Entities.Property> query)
        {
            return query.Where(p => p.Status == PropertyStatus.Available && p.User.IsActive && !p.User.IsBanned && p.Area.IsActive);
        }

        private static IQueryable<Entities.Property> WithCardNavigations(IQueryable<Entities.Property> query)
        {
            return query
                .Include(p => p.PropertyType).ThenInclude(t => t.PropertyCategory)
                .Include(p => p.Area)
                .Include(p => p.User).ThenInclude(u => u.BrokerProfile).ThenInclude(b => b.Company)
                .Include(p => p.propertyImages);
        }

        public async Task<PropertySearchResult> SearchPublicAsync(PropertySearchCriteria c, CancellationToken ct = default)
        {
            var query = PublicOnly(dbContext.Properties.AsNoTracking());

            if (c.UserId.HasValue)
            {
                var userId = c.UserId.Value;
                query = query.Where(p => p.UserId == userId);
            }

            if (!string.IsNullOrWhiteSpace(c.Search))
            {
                var term = c.Search.Trim();
                query = query.Where(p => p.Title.Contains(term) || (p.Description != null && p.Description.Contains(term)));
            }

            if (c.ListingTypes.Count > 0)
            {
                var values = c.ListingTypes;
                query = query.Where(p => values.Contains(p.ListingType));
            }
            if (c.CategoryIds.Count > 0)
            {
                var values = c.CategoryIds;
                query = query.Where(p => values.Contains(p.PropertyType.CategoryId));
            }
            if (c.PropertyTypeIds.Count > 0)
            {
                var values = c.PropertyTypeIds;
                query = query.Where(p => values.Contains(p.PropertyTypeId));
            }
            if (c.AreaIds.Count > 0)
            {
                var values = c.AreaIds;
                query = query.Where(p => values.Contains(p.AreaId));
            }
            if (c.FinishingTypes.Count > 0)
            {
                var values = c.FinishingTypes;
                query = query.Where(p => p.FinishingType != null && values.Contains(p.FinishingType.Value));
            }
            if (c.RentPeriods.Count > 0)
            {
                var values = c.RentPeriods;
                query = query.Where(p => p.ListingType == ListingType.Rent && p.RentPeriod != null && values.Contains(p.RentPeriod.Value));
            }
            if (c.Bedrooms.Count > 0)
            {
                var exact = c.Bedrooms.Where(n => n < 4).ToList();
                var fourPlus = c.Bedrooms.Any(n => n >= 4);
                query = query.Where(p => p.Bedrooms != null && (exact.Contains(p.Bedrooms.Value) || (fourPlus && p.Bedrooms.Value >= 4)));
            }
            if (c.Bathrooms.Count > 0)
            {
                var exact = c.Bathrooms.Where(n => n < 4).ToList();
                var fourPlus = c.Bathrooms.Any(n => n >= 4);
                query = query.Where(p => p.Bathrooms != null && (exact.Contains(p.Bathrooms.Value) || (fourPlus && p.Bathrooms.Value >= 4)));
            }

            if (c.MinPrice.HasValue) { var v = c.MinPrice.Value; query = query.Where(p => p.Price >= v); }
            if (c.MaxPrice.HasValue) { var v = c.MaxPrice.Value; query = query.Where(p => p.Price <= v); }
            if (c.MinSize.HasValue) { var v = c.MinSize.Value; query = query.Where(p => p.SizeM2 >= v); }
            if (c.MaxSize.HasValue) { var v = c.MaxSize.Value; query = query.Where(p => p.SizeM2 <= v); }

            var total = await query.CountAsync(ct);

            var priceUnits = await query
                .Select(p => p.ListingType == ListingType.Rent && p.RentPeriod != null ? (int)p.RentPeriod.Value : 0)
                .Distinct()
                .CountAsync(ct);

            var ordered = c.SortBy switch
            {
                PropertySortOrder.PriceLowToHigh => query.OrderBy(p => p.Price).ThenBy(p => p.Id),
                PropertySortOrder.PriceHighToLow => query.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
                PropertySortOrder.SizeLargest => query.OrderByDescending(p => p.SizeM2).ThenBy(p => p.Id),
                _ => query.OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Id),
            };

            var page = Math.Max(1, c.Page);
            var size = Math.Max(1, c.PageSize);

            var items = await WithCardNavigations(ordered.Skip((page - 1) * size).Take(size)).ToListAsync(ct);

            return new PropertySearchResult { Items = items, TotalCount = total, PriceUnitsCount = priceUnits };
        }

        public Task<Entities.Property?> GetDetailsAsync(int id, CancellationToken ct = default)
        {
            return dbContext.Properties.AsNoTracking()
                .Include(p => p.PropertyType).ThenInclude(t => t.PropertyCategory)
                .Include(p => p.Area)
                .Include(p => p.User).ThenInclude(u => u.Role)
                .Include(p => p.User).ThenInclude(u => u.BrokerProfile).ThenInclude(b => b.Company)
                .Include(p => p.propertyImages)
                .FirstOrDefaultAsync(p => p.Id == id, ct);
        }

        public Task<Entities.Property?> GetWithImagesAsync(int id, CancellationToken ct = default)
        {
            return dbContext.Properties
                .Include(p => p.propertyImages)
                .FirstOrDefaultAsync(p => p.Id == id, ct);
        }

        public Task<List<Entities.Property>> GetRelatedPublicAsync(int propertyId, int propertyTypeId, int areaId, int take, CancellationToken ct = default)
        {
            var query = PublicOnly(dbContext.Properties.AsNoTracking()).Where(p => p.Id != propertyId);
            var ordered = query
                .OrderByDescending(p => p.PropertyTypeId == propertyTypeId)
                .ThenByDescending(p => p.AreaId == areaId)
                .ThenByDescending(p => p.CreatedAt);
            return WithCardNavigations(ordered.Take(take)).ToListAsync(ct);
        }

        public async Task<PagedEntities<Entities.Property>> GetByUserAsync(int userId, string? search, PropertyStatus? status, int page, int pageSize, CancellationToken ct = default)
        {
            var query = dbContext.Properties.AsNoTracking().Where(p => p.UserId == userId);

            if (status.HasValue)
            {
                var s = status.Value;
                query = query.Where(p => p.Status == s);
            }
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(p => p.Title.Contains(term));
            }

            var total = await query.CountAsync(ct);
            var p0 = Math.Max(1, page);
            var size = Math.Max(1, pageSize);

            var items = await query
                .OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
                .Skip((p0 - 1) * size).Take(size)
                .Include(p => p.PropertyType)
                .Include(p => p.Area)
                .Include(p => p.propertyImages)
                .ToListAsync(ct);

            return new PagedEntities<Entities.Property> { Items = items, TotalCount = total };
        }

        public async Task<Dictionary<PropertyStatus, int>> GetStatusCountsByUserAsync(int userId, CancellationToken ct = default)
        {
            var statuses = await dbContext.Properties.AsNoTracking()
                .Where(p => p.UserId == userId)
                .Select(p => p.Status)
                .ToListAsync(ct);
            return statuses.GroupBy(s => s).ToDictionary(g => g.Key, g => g.Count());
        }

        public Task<bool> IsPublicAsync(int id, CancellationToken ct = default)
        {
            return PublicOnly(dbContext.Properties.AsNoTracking()).AnyAsync(p => p.Id == id, ct);
        }

        public async Task IncrementViewsAsync(int id, CancellationToken ct = default)
        {
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE [Properties] SET [ViewsCount] = [ViewsCount] + 1 WHERE [Id] = {id}", ct);
        }

        public async Task<bool> RemoveWithDependenciesAsync(int id, CancellationToken ct = default)
        {
            var property = await dbContext.Properties
                .Include(p => p.propertyImages)
                .Include(p => p.favorites)
                .FirstOrDefaultAsync(p => p.Id == id, ct);
            if (property is null) return false;

            dbContext.Favorites.RemoveRange(property.favorites);
            dbContext.PropertyImages.RemoveRange(property.propertyImages);
            dbContext.Properties.Remove(property);
            return true;
        }

        public async Task<PagedEntities<Entities.Property>> GetAdminListAsync(PropertyAdminCriteria c, CancellationToken ct = default)
        {
            var query = dbContext.Properties.AsNoTracking().AsQueryable();

            if (c.Status.HasValue) { var v = c.Status.Value; query = query.Where(p => p.Status == v); }
            if (c.ListingType.HasValue) { var v = c.ListingType.Value; query = query.Where(p => p.ListingType == v); }
            if (c.PropertyTypeId.HasValue) { var v = c.PropertyTypeId.Value; query = query.Where(p => p.PropertyTypeId == v); }
            if (!string.IsNullOrWhiteSpace(c.Search))
            {
                var term = c.Search.Trim();
                query = query.Where(p => p.Title.Contains(term) || p.User.FullName.Contains(term) || p.Area.Name.Contains(term));
            }

            var total = await query.CountAsync(ct);
            var page = Math.Max(1, c.Page);
            var size = Math.Max(1, c.PageSize);

            var items = await query
                .OrderBy(p => p.Status == PropertyStatus.Pending ? 0 : 1)
                .ThenByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
                .Skip((page - 1) * size).Take(size)
                .Include(p => p.Area)
                .Include(p => p.User)
                .Include(p => p.propertyImages)
                .ToListAsync(ct);

            return new PagedEntities<Entities.Property> { Items = items, TotalCount = total };
        }

        public Task<Entities.Property?> GetAdminDetailsAsync(int id, CancellationToken ct = default)
        {
            return dbContext.Properties
                .Include(p => p.propertyImages)
                .Include(p => p.Area)
                .Include(p => p.PropertyType).ThenInclude(t => t.PropertyCategory)
                .Include(p => p.User).ThenInclude(u => u.Role)
                .Include(p => p.User).ThenInclude(u => u.BrokerProfile!).ThenInclude(b => b.Company)
                .AsSplitQuery()
                .FirstOrDefaultAsync(p => p.Id == id, ct);
        }

        public Task<int> CountByUserAsync(int userId, CancellationToken ct = default)
        {
            return dbContext.Properties.CountAsync(p => p.UserId == userId, ct);
        }

        public async Task<Dictionary<PropertyStatus, int>> GetStatusCountsAsync(CancellationToken ct = default)
        {
            var groups = await dbContext.Properties.AsNoTracking()
                .GroupBy(p => p.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync(ct);
            return groups.ToDictionary(g => g.Status, g => g.Count);
        }

        public Task<int> GetTotalViewsByUserAsync(int userId, CancellationToken ct = default)
        {
            return dbContext.Properties.Where(p => p.UserId == userId).SumAsync(p => p.ViewsCount, ct);
        }

        
    }
}