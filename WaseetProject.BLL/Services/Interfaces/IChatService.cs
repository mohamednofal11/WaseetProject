using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.ChatViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    public interface IChatService
    {
        Task<List<ChatListItemViewModel>> GetConversationsAsync(int userId, CancellationToken ct = default);
        Task<ServiceResult<int?>> FindOrCheckStartAsync(int userId, int propertyId, CancellationToken ct = default);
        Task<ServiceResult<ChatConversationViewModel>> GetNewConversationAsync(int userId, int propertyId, CancellationToken ct = default);
        Task<ServiceResult<int>> StartAsync(int userId, int propertyId, string body, CancellationToken ct = default);
        Task<ServiceResult<ChatConversationViewModel>> GetConversationAsync(int userId, int inquiryId, CancellationToken ct = default);
        Task<ServiceResult<List<ChatMessageViewModel>>> GetMessagesAfterAsync(int userId, int inquiryId, int afterId, CancellationToken ct = default);
        Task<ServiceResult<ChatMessageViewModel>> SendAsync(int userId, int inquiryId, string body, CancellationToken ct = default);
        Task<int> CountUnreadAsync(int userId, CancellationToken ct = default);
    }
}
