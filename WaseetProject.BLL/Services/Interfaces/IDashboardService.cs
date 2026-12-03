using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.DashboardViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    public interface IDashboardService
    {
        // الصفحة الرئيسية للمالك/السمسار/المكتب: أرقام عقاراته وآخر 5
        Task<AccountDashboardViewModel> GetAccountDashboardAsync(int userId, CancellationToken ct = default);

        Task<ServiceResult<AdminDashboardViewModel>> GetAdminDashboardAsync(int adminId, CancellationToken ct = default);
    }
}
