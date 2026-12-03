using WaseetProject.BLL.ViewModels.PropertyViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    public interface ILookupService
    {
        // التصنيفات + الأنواع + المناطق النشطة للـ dropdowns والفلاتر
        Task<PropertyLookupsViewModel> GetPropertyLookupsAsync(CancellationToken ct = default);
    }
}
