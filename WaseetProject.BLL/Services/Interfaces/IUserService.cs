using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.UserViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    public interface IUserService
    {
        Task<ServiceResult<UserProfileViewModel>> GetProfileAsync(int userId, CancellationToken ct = default);
        Task<ServiceResult<UserProfileViewModel>> UpdateProfileAsync(int userId, EditProfileViewModel model, CancellationToken ct = default);

        Task<ServiceResult<BrokerProfileViewModel>> UpdateBrokerProfileAsync(int userId, EditBrokerProfileViewModel model, CancellationToken ct = default);

        Task<ServiceResult<AdvertiserProfileViewModel>> GetAdvertiserProfileAsync(int advertiserId, int? viewerId, CancellationToken ct = default);
    }
}
