using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.DAL.Repository.Criteria;

namespace WaseetProject.DAL.Repository.Interfaces
{
    public interface IContactMessageRepository
    {
        void Add(ContactMessage message);
        void AddReply(ContactReply reply);
        Task<ContactMessage?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ContactMessage?> GetWithRepliesAsync(int id, CancellationToken ct = default);
        Task<List<ContactReply>> GetRepliesAfterAsync(int messageId, int afterId, CancellationToken ct = default);
        Task<PagedEntities<ContactMessage>> GetPageAsync(ContactMessageStatus? status, int page, int pageSize, CancellationToken ct = default);
        Task<List<ContactMessage>> GetByUserAsync(int userId, CancellationToken ct = default);
        Task<Dictionary<int, int>> CountUnreadRepliesAsync(IEnumerable<int> messageIds, bool fromAdmin, CancellationToken ct = default);
        Task MarkRepliesReadAsync(int messageId, bool fromAdmin, CancellationToken ct = default);
        Task<Dictionary<ContactMessageStatus, int>> GetCountsAsync(CancellationToken ct = default);
        Task<int> CountByUserSinceAsync(int userId, DateTime since, CancellationToken ct = default);
        Task<int> CountRepliesBySenderSinceAsync(int userId, DateTime since, CancellationToken ct = default);
        Task<int> CompleteAsync();
    }
}
