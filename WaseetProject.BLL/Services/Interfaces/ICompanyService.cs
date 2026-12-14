using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.CompanyViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    public interface ICompanyService
    {
        Task<ServiceResult<CompanyDetailsViewModel>> GetMyCompanyAsync(int userId, CancellationToken ct = default);

        Task<ServiceResult<CompanyDetailsViewModel>> SaveMyCompanyAsync(int userId, EditCompanyViewModel model, CancellationToken ct = default);

        Task<ServiceResult<AdminCompanyListViewModel>> GetCompaniesAsync(int adminId, AdminCompanyFilterViewModel filter, CancellationToken ct = default);

        Task<ServiceResult> SetApprovalAsync(int adminId, ChangeCompanyApprovalViewModel model, CancellationToken ct = default);
    }
}
