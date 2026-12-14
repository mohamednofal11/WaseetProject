using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.AdminViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    public interface IAdminPanelService
    {
        Task<AdminDashboardViewModel> GetDashboardAsync(CancellationToken ct = default);
        Task<AdminSidebarCounts> GetSidebarCountsAsync(int adminId, CancellationToken ct = default);
        Task<List<PendingEditItemViewModel>> GetPendingEditsAsync(CancellationToken ct = default);
        Task<ServiceResult> ReviewEditAsync(int adminId, int propertyId, bool approve, string? reason, CancellationToken ct = default);
        Task<List<VerificationRequestItemViewModel>> GetVerificationRequestsAsync(CancellationToken ct = default);
        Task<List<AdminCompanyItemViewModel>> GetCompaniesAsync(string? search, CancellationToken ct = default);
        Task<ServiceResult> SetCompanyActiveAsync(int adminId, int companyId, bool active, CancellationToken ct = default);
    }
}
