using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.ContactViewModel;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.Services.Interfaces
{
    public interface IContactService
    {
        Task<ContactFormViewModel> GetFormAsync(int? userId, CancellationToken ct = default);
        Task<ServiceResult> SendAsync(int? userId, string clientKey, ContactFormViewModel model, CancellationToken ct = default);
        Task<ServiceResult<ContactMessagesPageViewModel>> GetListAsync(int adminId, ContactMessageStatus? status, int page, CancellationToken ct = default);
        Task<ServiceResult<ContactMessageItemViewModel>> GetAsync(int adminId, int id, CancellationToken ct = default);
        Task<ServiceResult> ResolveAsync(int adminId, int id, CancellationToken ct = default);
        Task<ServiceResult> ReopenAsync(int adminId, int id, CancellationToken ct = default);
        Task<List<ContactMessageItemViewModel>> GetMineAsync(int userId, CancellationToken ct = default);
        Task<ServiceResult<ContactMessageItemViewModel>> GetMineByIdAsync(int userId, int id, CancellationToken ct = default);
        Task<ServiceResult<SupportRepliesViewModel>> GetRepliesAfterAsync(int userId, bool asAdmin, int id, int afterId, CancellationToken ct = default);
        Task<ServiceResult<SupportReplyViewModel>> ReplyAsync(int userId, bool asAdmin, int id, string? body, CancellationToken ct = default);
    }
}
