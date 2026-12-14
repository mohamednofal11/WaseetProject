using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.UserViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    public interface IPasswordResetService
    {
        Task RequestAsync(string email, Func<string, string> buildLink, CancellationToken ct = default);

        Task<bool> IsValidTokenAsync(string token, CancellationToken ct = default);

        Task<ServiceResult> ResetAsync(ResetPasswordViewModel model, CancellationToken ct = default);
    }
}