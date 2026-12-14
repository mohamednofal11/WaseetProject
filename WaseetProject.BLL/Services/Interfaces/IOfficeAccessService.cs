using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.DashboardViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
  
    public interface IOfficeAccessService
    {
       
        Task<ServiceResult<PropertyScope>> GetPropertyScopeAsync(int userId, CancellationToken ct = default);

      
        Task<AccountDashboardViewModel> GetEmployeeDashboardAsync(PropertyScope scope, CancellationToken ct = default);
    }
}
