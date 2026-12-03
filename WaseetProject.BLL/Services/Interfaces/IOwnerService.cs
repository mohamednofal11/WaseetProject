using WaseetProject.BLL.ViewModels.OwnerViewModel;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.Services.Interfaces
{
    // كل اللي المالك بيعمله في عقاراته: عرض / إضافة / تعديل / حذف
    public interface IOwnerService
    {
        // عقارات المالك (مع بحث بالعنوان وفلتر بالحالة)
        // assignedAgentId (للموظف): بيقصر النتيجة على العقارات المسندة له. وفي GetMyPropertyAsync نفس الشرط. وفي CreateAsync بيسند العقار الجديد للموظف.
        Task<List<Property>> GetMyPropertiesAsync(int userId, string? search, PropertyStatus? status, int? assignedAgentId = null);

        // عقار واحد بصوره، بس لو بتاع المالك ده (غير كده بيرجع null)
        Task<Property?> GetMyPropertyAsync(int userId, int id, int? assignedAgentId = null);

        // بيحوّل العقار لفورم التعديل
        OwnerPropertyViewModel ToViewModel(Property property);

        // العقار الجديد بيتحفظ Pending لحد ما الأدمن يوافق، وبيرجع Id العقار
        Task<int> CreateAsync(int userId, OwnerPropertyViewModel model, List<string> imageUrls, int? assignedAgentId = null);

        // أي تعديل بيرجّع الإعلان Pending عشان الأدمن يراجعه
        Task UpdateAsync(Property property, OwnerPropertyViewModel model, List<int> removedImageIds, List<string> newImageUrls);

        Task DeleteAsync(Property property);

        // القوائم والتأكد من الاختيارات
        Task<List<PropertyType>> GetPropertyTypesAsync();
        Task<List<Area>> GetAreasAsync();
        Task<bool> PropertyTypeExistsAsync(int id);
        Task<bool> AreaExistsAsync(int id);
    }
}
