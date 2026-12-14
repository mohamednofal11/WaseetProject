using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.AdminViewModel;
using WaseetProject.BLL.ViewModels.UserViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    public interface IAdminUserService
    {
        Task<ServiceResult<AdminUserListViewModel>> GetUsersAsync(int adminId, AdminUserFilterViewModel filter, CancellationToken ct = default);

        Task<ServiceResult<AdminUserDetailsViewModel>> GetDetailsAsync(int adminId, int userId, CancellationToken ct = default);

        Task<ServiceResult> SetActiveAsync(int adminId, ChangeUserActiveViewModel model, CancellationToken ct = default);

        Task<ServiceResult> SetVerificationAsync(int adminId, ChangeUserVerificationViewModel model, CancellationToken ct = default);

        Task<AdminUserStatsViewModel> GetStatsAsync(CancellationToken ct = default);

        Task<ServiceResult> BanAsync(int adminId, BanUserViewModel model, CancellationToken ct = default);

        Task<ServiceResult> UnbanAsync(int adminId, int userId, CancellationToken ct = default);
    }
}
