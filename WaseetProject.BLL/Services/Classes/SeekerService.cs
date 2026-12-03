using Microsoft.EntityFrameworkCore;
using WaseetProject.BLL.Mapping;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.PropertyViewModel;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.Services.Classes
{
    public class SeekerService : ISeekerService
    {
        private const int MaxPageSize = 48;
        private const int RelatedCount = 3;

        private readonly WaseetDbContext context;

        public SeekerService(WaseetDbContext _context)
        {
            context = _context;
        }

        // البحث

        public async Task<PropertyListViewModel> SearchAsync(PropertyFilterViewModel filter, int? userId)
        {
            filter.Page = Math.Max(1, filter.Page);
            filter.PageSize = Math.Clamp(filter.PageSize, 1, MaxPageSize);

            var query = PublicProperties();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var term = filter.Search.Trim();
                query = query.Where(p => p.Title.Contains(term) || (p.Description != null && p.Description.Contains(term)));
            }

            if (filter.ListingTypes.Count > 0)
            {
                var listingTypes = filter.ListingTypes;
                query = query.Where(p => listingTypes.Contains(p.ListingType));
            }

            if (filter.CategoryIds.Count > 0)
            {
                var categoryIds = filter.CategoryIds;
                query = query.Where(p => categoryIds.Contains(p.PropertyType.CategoryId));
            }

            if (filter.PropertyTypeIds.Count > 0)
            {
                var typeIds = filter.PropertyTypeIds;
                query = query.Where(p => typeIds.Contains(p.PropertyTypeId));
            }

            if (filter.AreaIds.Count > 0)
            {
                var areaIds = filter.AreaIds;
                query = query.Where(p => areaIds.Contains(p.AreaId));
            }

            if (filter.FinishingTypes.Count > 0)
            {
                var finishingTypes = filter.FinishingTypes;
                query = query.Where(p => p.FinishingType != null && finishingTypes.Contains(p.FinishingType.Value));
            }

            if (filter.RentPeriods.Count > 0)
            {
                var rentPeriods = filter.RentPeriods;
                query = query.Where(p => p.ListingType == ListingType.Rent && p.RentPeriod != null && rentPeriods.Contains(p.RentPeriod.Value));
            }

            // الغرف والحمامات: القيمة 4 معناها "4 فأكتر"
            if (filter.Bedrooms.Count > 0)
            {
                var exact = filter.Bedrooms.Where(n => n < 4).ToList();
                var fourPlus = filter.Bedrooms.Any(n => n >= 4);
                query = query.Where(p => p.Bedrooms != null && (exact.Contains(p.Bedrooms.Value) || (fourPlus && p.Bedrooms.Value >= 4)));
            }

            if (filter.Bathrooms.Count > 0)
            {
                var exact = filter.Bathrooms.Where(n => n < 4).ToList();
                var fourPlus = filter.Bathrooms.Any(n => n >= 4);
                query = query.Where(p => p.Bathrooms != null && (exact.Contains(p.Bathrooms.Value) || (fourPlus && p.Bathrooms.Value >= 4)));
            }

            if (filter.MinPrice.HasValue)
            {
                var minPrice = filter.MinPrice.Value;
                query = query.Where(p => p.Price >= minPrice);
            }
            if (filter.MaxPrice.HasValue)
            {
                var maxPrice = filter.MaxPrice.Value;
                query = query.Where(p => p.Price <= maxPrice);
            }
            if (filter.MinSize.HasValue)
            {
                var minSize = filter.MinSize.Value;
                query = query.Where(p => p.SizeM2 >= minSize);
            }
            if (filter.MaxSize.HasValue)
            {
                var maxSize = filter.MaxSize.Value;
                query = query.Where(p => p.SizeM2 <= maxSize);
            }

            var totalCount = await query.CountAsync();

            // الترتيب
            IOrderedQueryable<Property> ordered = filter.SortBy switch
            {
                PropertySortBy.PriceLowToHigh => query.OrderBy(p => p.Price),
                PropertySortBy.PriceHighToLow => query.OrderByDescending(p => p.Price),
                PropertySortBy.SizeLargest => query.OrderByDescending(p => p.SizeM2),
                _ => query.OrderByDescending(p => p.CreatedAt),
            };

            var items = await WithCardData(ordered.ThenBy(p => p.Id)
                    .Skip((filter.Page - 1) * filter.PageSize)
                    .Take(filter.PageSize))
                .AsNoTracking()
                .ToListAsync();

            var favoriteIds = await GetFavoriteIdsAsync(userId);

            return new PropertyListViewModel
            {
                Items = PropertyMapper.ToCards(items, favoriteIds),
                TotalCount = totalCount,
                Page = filter.Page,
                PageSize = filter.PageSize,
                Filter = filter,
            };
        }

        // التفاصيل

        public async Task<PropertyDetailsViewModel?> GetDetailsAsync(int id, int? userId)
        {
            var property = await context.Properties
                .Include(p => p.PropertyType).ThenInclude(t => t.PropertyCategory)
                .Include(p => p.Area)
                .Include(p => p.User).ThenInclude(u => u.Role)
                .Include(p => p.User).ThenInclude(u => u.BrokerProfile).ThenInclude(b => b.Company)
                .Include(p => p.propertyImages)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (property == null) return null;

            var isOwner = userId.HasValue && userId.Value == property.UserId;
            var isPublic = property.Status == PropertyStatus.Available && property.User.IsActive && property.Area.IsActive;

            // العقار غير المنشور مبيظهرش غير لصاحبه
            if (!isPublic && !isOwner) return null;

            // المشاهدات بتزيد لو الزائر مش صاحب العقار
            if (isPublic && !isOwner)
            {
                property.ViewsCount++;
                await context.SaveChangesAsync();
            }

            // عقارات مشابهة: نفس النوع، الأحدث الأول
            var related = await WithCardData(PublicProperties()
                    .Where(p => p.Id != id && p.PropertyTypeId == property.PropertyTypeId)
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(RelatedCount))
                .AsNoTracking()
                .ToListAsync();

            var favoriteIds = await GetFavoriteIdsAsync(userId);

            return PropertyMapper.ToDetails(property, favoriteIds.Contains(property.Id), PropertyMapper.ToCards(related, favoriteIds));
        }

        // المفضلة

        public async Task<List<PropertyCardViewModel>> GetFavoritesAsync(int userId)
        {
            var items = await WithCardData(PublicProperties().Where(p => p.favorites.Any(f => f.UserId == userId)))
                .OrderByDescending(p => p.CreatedAt)
                .AsNoTracking()
                .ToListAsync();

            // كلهم مفضلين فالقلب بيبقى مفعّل
            var favoriteIds = items.Select(p => p.Id).ToHashSet();
            return PropertyMapper.ToCards(items, favoriteIds);
        }

        public async Task<bool?> ToggleFavoriteAsync(int userId, int propertyId)
        {
            var favorite = await context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.PropertyId == propertyId);

            // موجود في المفضلة -> نشيله
            if (favorite != null)
            {
                context.Favorites.Remove(favorite);
                await context.SaveChangesAsync();
                return false;
            }

            // مش موجود -> نضيفه، بس لو العقار منشور
            var isPublic = await PublicProperties().AnyAsync(p => p.Id == propertyId);
            if (!isPublic) return null;

            context.Favorites.Add(new Favorite
            {
                UserId = userId,
                PropertyId = propertyId,
                CreatedAt = DateTime.Now,
            });
            await context.SaveChangesAsync();
            return true;
        }

        // الصفحة الرئيسية

        public async Task<List<PropertyCardViewModel>> GetLatestAsync(int count, int? userId)
        {
            var items = await WithCardData(PublicProperties()
                    .OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Id)
                    .Take(count))
                .AsNoTracking()
                .ToListAsync();

            var favoriteIds = await GetFavoriteIdsAsync(userId);
            return PropertyMapper.ToCards(items, favoriteIds);
        }

        // عدد العقارات المنشورة لكل نوع (Id النوع -> العدد)
        public async Task<Dictionary<int, int>> CountByTypeAsync()
        {
            return await PublicProperties()
                .GroupBy(p => p.PropertyTypeId)
                .Select(g => new { Id = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Id, x => x.Count);
        }

        // عدد العقارات المنشورة لكل منطقة (Id المنطقة -> العدد)
        public async Task<Dictionary<int, int>> CountByAreaAsync()
        {
            return await PublicProperties()
                .GroupBy(p => p.AreaId)
                .Select(g => new { Id = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Id, x => x.Count);
        }

        // مساعدات

        // العقارات اللي بتظهر للعامة: منشورة + صاحبها نشط + المنطقة نشطة
        private IQueryable<Property> PublicProperties()
        {
            return context.Properties
                .Where(p => p.Status == PropertyStatus.Available && p.User.IsActive && p.Area.IsActive);
        }

        // البيانات اللي كارت العقار محتاجها
        private static IQueryable<Property> WithCardData(IQueryable<Property> query)
        {
            return query
                .Include(p => p.PropertyType).ThenInclude(t => t.PropertyCategory)
                .Include(p => p.Area)
                .Include(p => p.User).ThenInclude(u => u.BrokerProfile).ThenInclude(b => b.Company)
                .Include(p => p.propertyImages);
        }

        // ids العقارات اللي المستخدم حافظها (عشان القلب يتلوّن)، والزائر مفيش عنده مفضلة
        private async Task<HashSet<int>> GetFavoriteIdsAsync(int? userId)
        {
            if (userId == null) return new HashSet<int>();

            var id = userId.Value;
            var ids = await context.Favorites
                .Where(f => f.UserId == id)
                .Select(f => f.PropertyId)
                .ToListAsync();
            return ids.ToHashSet();
        }
    }
}