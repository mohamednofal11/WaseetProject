using WaseetProject.BLL.ViewModels.PropertyViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    // كل اللي الباحث بيعمله: بحث وتصفح، تفاصيل عقار، والمفضلة
    public interface ISeekerService
    {
        // البحث والفلترة في العقارات المنشورة (userId = null لو زائر)
        Task<PropertyListViewModel> SearchAsync(PropertyFilterViewModel filter, int? userId);

        // تفاصيل عقار: غير المنشور بيظهر لصاحبه بس، والمشاهدات بتتحسب للزوار بس (بيرجع null لو مش متاح)
        Task<PropertyDetailsViewModel?> GetDetailsAsync(int id, int? userId);

        // المفضلة
        Task<List<PropertyCardViewModel>> GetFavoritesAsync(int userId);

        // true = اتضاف للمفضلة، false = اتشال منها، null = العقار مش متاح للإضافة
        Task<bool?> ToggleFavoriteAsync(int userId, int propertyId);

        // الصفحة الرئيسية
        Task<List<PropertyCardViewModel>> GetLatestAsync(int count, int? userId);
        Task<Dictionary<int, int>> CountByTypeAsync();
        Task<Dictionary<int, int>> CountByAreaAsync();
    }
}
