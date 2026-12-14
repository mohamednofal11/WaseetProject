using WaseetProject.BLL.ViewModels.PropertyViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    public interface ILookupService
    {
        Task<PropertyLookupsViewModel> GetPropertyLookupsAsync(CancellationToken ct = default);
    }
}
