using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.ReportViewModel;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.Services.Interfaces
{
    public interface IReportService
    {
        Task<ServiceResult> CreateAsync(int reporterId, CreateReportViewModel model, CancellationToken ct = default);
        Task<AdminReportsViewModel> GetListAsync(ReportStatus? status, CancellationToken ct = default);
        Task<ServiceResult> ResolveAsync(int adminId, int reportId, CancellationToken ct = default);
        Task<ServiceResult<string>> SuspendListingAsync(int adminId, int reportId, string? reason, CancellationToken ct = default);
    }
}
