using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.UserViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    public interface IAuthService
    {
        Task<ServiceResult<CurrentUserViewModel>> RegisterAsync(RegisterViewModel model, CancellationToken ct = default);
        Task<ServiceResult<CurrentUserViewModel>> LoginAsync(LoginViewModel model, CancellationToken ct = default);
        Task<ServiceResult> ChangePasswordAsync(int userId, ChangePasswordViewModel model, CancellationToken ct = default);

        Task<CurrentUserViewModel?> GetCurrentUserAsync(int userId, CancellationToken ct = default);
    }
}
