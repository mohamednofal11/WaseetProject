using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.InquiryViewModel;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.Services.Interfaces
{
    public interface IInquiryService
    {
        Task<ServiceResult> SendAsync(int senderId, SendInquiryViewModel model, CancellationToken ct = default);

        Task<InquiriesInboxViewModel> GetInboxAsync(int receiverId, InquiryStatus? status, CancellationToken ct = default);

        Task<ServiceResult> SetStatusAsync(int receiverId, int inquiryId, InquiryStatus status, CancellationToken ct = default);
    }
}