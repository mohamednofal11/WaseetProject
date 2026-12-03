using Microsoft.EntityFrameworkCore;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.OwnerViewModel;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.Services.Classes
{
    public class OwnerService : IOwnerService
    {
        private readonly WaseetDbContext context;

        public OwnerService(WaseetDbContext _context)
        {
            context = _context;
        }

        // عرض

        public async Task<List<Property>> GetMyPropertiesAsync(int userId, string? search, PropertyStatus? status, int? assignedAgentId = null)
        {
            var query = context.Properties
                .Include(p => p.PropertyType)
                .Include(p => p.Area)
                .Include(p => p.propertyImages)
                .Where(p => p.UserId == userId);

            if (assignedAgentId.HasValue)
            {
                var agentId = assignedAgentId.Value;
                query = query.Where(p => p.Assignments.Any(a => a.AgentUserId == agentId && a.EndedAt == null));
            }

            if (status.HasValue)
            {
                var selectedStatus = status.Value;
                query = query.Where(p => p.Status == selectedStatus);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(p => p.Title.Contains(term));
            }

            return await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
        }

        public async Task<Property?> GetMyPropertyAsync(int userId, int id, int? assignedAgentId = null)
        {
            return await context.Properties
                .Include(p => p.propertyImages)
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId && (assignedAgentId == null || p.Assignments.Any(a => a.AgentUserId == assignedAgentId && a.EndedAt == null)));
        }

        public OwnerPropertyViewModel ToViewModel(Property property)
        {
            return new OwnerPropertyViewModel
            {
                Id = property.Id,
                Title = property.Title,
                Description = property.Description ?? string.Empty,
                ListingType = property.ListingType,
                RentPeriod = property.RentPeriod,
                PropertyTypeId = property.PropertyTypeId,
                AreaId = property.AreaId,
                Price = property.Price,
                SizeM2 = property.SizeM2,
                Bedrooms = property.Bedrooms,
                Bathrooms = property.Bathrooms,
                Floor = property.Floor,
                FinishingType = property.FinishingType,
            };
        }

        // إضافة

        public async Task<int> CreateAsync(int userId, OwnerPropertyViewModel model, List<string> imageUrls, int? assignedAgentId = null)
        {
            var property = new Property
            {
                UserId = userId,
                Status = PropertyStatus.Pending,
                CreatedAt = DateTime.Now,
            };
            FillProperty(property, model);

            // [المكاتب والموظفين] الموظف اللي أضاف العقار بيتسند له تلقائي (بنفس الحفظ)
            if (assignedAgentId.HasValue)
            {
                property.Assignments.Add(new PropertyAssignment
                {
                    AgentUserId = assignedAgentId.Value,
                    AssignedByUserId = assignedAgentId.Value,
                    AssignedAt = DateTime.Now,
                });
            }

            // أول صورة هي الصورة الرئيسية
            for (var i = 0; i < imageUrls.Count; i++)
            {
                property.propertyImages.Add(new PropertyImage
                {
                    Url = imageUrls[i],
                    SortOrder = i,
                    IsMain = i == 0,
                });
            }

            context.Properties.Add(property);
            await context.SaveChangesAsync();
            return property.Id;
        }

        // تعديل

        public async Task UpdateAsync(Property property, OwnerPropertyViewModel model, List<int> removedImageIds, List<string> newImageUrls)
        {
            // 1) مسح الصور اللي المالك علّم عليها (بس من صور العقار ده)
            var imagesToRemove = property.propertyImages
                .Where(i => removedImageIds.Contains(i.Id))
                .ToList();
            context.PropertyImages.RemoveRange(imagesToRemove);

            var remaining = property.propertyImages
                .Where(i => !removedImageIds.Contains(i.Id))
                .ToList();

            // 2) إضافة الصور الجديدة بعد الصور الباقية
            var nextOrder = remaining.Count == 0 ? 0 : remaining.Max(i => i.SortOrder) + 1;
            foreach (var url in newImageUrls)
            {
                var image = new PropertyImage { Url = url, SortOrder = nextOrder++ };
                property.propertyImages.Add(image);
                remaining.Add(image);
            }

            // 3) لازم يفضل في صورة رئيسية: لو مفيش، أول صورة بتبقى الرئيسية
            if (remaining.Count > 0 && !remaining.Any(i => i.IsMain))
                remaining.OrderBy(i => i.SortOrder).First().IsMain = true;

            // 4) البيانات
            FillProperty(property, model);
            property.Status = PropertyStatus.Pending;
            property.UpdatedAt = DateTime.Now;

            await context.SaveChangesAsync();
        }

        // حذف

        public async Task DeleteAsync(Property property)
        {
            // المفضلة مربوطة بالعقار (Restrict) فلازم تتمسح الأول
            var favorites = await context.Favorites
                .Where(f => f.PropertyId == property.Id)
                .ToListAsync();
            context.Favorites.RemoveRange(favorites);

            context.PropertyImages.RemoveRange(property.propertyImages.ToList());
            context.Properties.Remove(property);
            await context.SaveChangesAsync();
        }

        // القوائم

        public async Task<List<PropertyType>> GetPropertyTypesAsync()
        {
            return await context.PropertyTypes.AsNoTracking()
                .OrderBy(t => t.CategoryId).ThenBy(t => t.Id)
                .ToListAsync();
        }

        public async Task<List<Area>> GetAreasAsync()
        {
            return await context.Areas.AsNoTracking()
                .Where(a => a.IsActive)
                .OrderBy(a => a.Name)
                .ToListAsync();
        }

        public async Task<bool> PropertyTypeExistsAsync(int id)
        {
            return await context.PropertyTypes.AnyAsync(t => t.Id == id);
        }

        public async Task<bool> AreaExistsAsync(int id)
        {
            return await context.Areas.AnyAsync(a => a.Id == id && a.IsActive);
        }

        // مساعد: بينقل بيانات الفورم للعقار (بيتستخدم في الإضافة والتعديل)

        private static void FillProperty(Property property, OwnerPropertyViewModel model)
        {
            property.Title = model.Title.Trim();
            property.Description = model.Description.Trim();
            property.Price = model.Price;
            property.ListingType = model.ListingType;
            property.RentPeriod = model.ListingType == ListingType.Rent ? model.RentPeriod : null;
            property.SizeM2 = model.SizeM2;
            property.Bedrooms = model.Bedrooms;
            property.Bathrooms = model.Bathrooms;
            property.Floor = model.Floor;
            property.FinishingType = model.FinishingType;
            property.PropertyTypeId = model.PropertyTypeId;
            property.AreaId = model.AreaId;
        }
    }
}
