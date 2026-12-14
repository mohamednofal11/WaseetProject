using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.UserViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    public interface IPhoneVerificationService
    {
        Task<VerifyPhoneViewModel?> GetStatusAsync(int userId, CancellationToken ct = default);

        Task<ServiceResult> SendCodeAsync(int userId, CancellationToken ct = default);

        Task<ServiceResult> VerifyAsync(int userId, string code, CancellationToken ct = default);
    }
}
