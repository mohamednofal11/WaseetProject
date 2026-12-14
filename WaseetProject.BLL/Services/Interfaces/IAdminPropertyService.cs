using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.PropertyViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    public interface IAdminPropertyService
    {
        Task<ServiceResult<AdminPropertyListViewModel>> GetListAsync(int adminId, AdminPropertyFilterViewModel filter, CancellationToken ct = default);

        Task<ServiceResult> ChangeStatusAsync(int adminId, ChangePropertyStatusViewModel model, CancellationToken ct = default);
        Task<ServiceResult<AdminListingDetailsViewModel>> GetDetailsAsync(int adminId, int id, CancellationToken ct = default);
        Task<ServiceResult<string>> DecideAsync(int adminId, int id, ListingDecision decision, string? reason, CancellationToken ct = default);
    }
}
