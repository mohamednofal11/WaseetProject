using Microsoft.EntityFrameworkCore;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.DAL.Repository.Criteria;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.DAL.Repository.Classes
{
    public class ContactMessageRepository : IContactMessageRepository
    {
        private readonly WaseetDbContext dbContext;

        public ContactMessageRepository(WaseetDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public void Add(ContactMessage message)
        {
            dbContext.ContactMessages.Add(message);
        }

        public void AddReply(ContactReply reply)
        {
            dbContext.ContactReplies.Add(reply);
        }

        public Task<ContactMessage?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return dbContext.ContactMessages
                .Include(m => m.User).ThenInclude(u => u!.Role)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public Task<ContactMessage?> GetWithRepliesAsync(int id, CancellationToken ct = default)
        {
            return dbContext.ContactMessages.AsNoTracking()
                .Include(m => m.User).ThenInclude(u => u!.Role)
                .Include(m => m.Replies.OrderBy(r => r.Id))
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public Task<List<ContactReply>> GetRepliesAfterAsync(int messageId, int afterId, CancellationToken ct = default)
        {
            return dbContext.ContactReplies.AsNoTracking()
                .Where(r => r.ContactMessageId == messageId && r.Id > afterId)
                .OrderBy(r => r.Id)
                .Take(200)
                .ToListAsync(ct);
        }

        public async Task<PagedEntities<ContactMessage>> GetPageAsync(ContactMessageStatus? status, int page, int pageSize, CancellationToken ct = default)
        {
            var query = dbContext.ContactMessages.AsNoTracking().AsQueryable();
            if (status.HasValue) { var s = status.Value; query = query.Where(m => m.Status == s); }

            var total = await query.CountAsync(ct);
            var items = await query
                .OrderBy(m => m.Status == ContactMessageStatus.New ? 0 : m.Status == ContactMessageStatus.InProgress ? 1 : 2)
                .ThenByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id)
                .Skip((Math.Max(1, page) - 1) * pageSize).Take(pageSize)
                .ToListAsync(ct);

            return new PagedEntities<ContactMessage> { Items = items, TotalCount = total };
        }

        public Task<List<ContactMessage>> GetByUserAsync(int userId, CancellationToken ct = default)
        {
            return dbContext.ContactMessages.AsNoTracking()
                .Include(m => m.Replies)
                .Where(m => m.UserId == userId)
                .OrderByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id)
                .Take(200)
                .ToListAsync(ct);
        }

        public async Task<Dictionary<int, int>> CountUnreadRepliesAsync(IEnumerable<int> messageIds, bool fromAdmin, CancellationToken ct = default)
        {
            var ids = messageIds.ToList();
            if (ids.Count == 0) return new Dictionary<int, int>();
            var groups = await dbContext.ContactReplies.AsNoTracking()
                .Where(r => ids.Contains(r.ContactMessageId) && r.IsFromAdmin == fromAdmin && r.ReadAt == null)
                .GroupBy(r => r.ContactMessageId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToListAsync(ct);
            return groups.ToDictionary(g => g.Key, g => g.Count);
        }

        public Task MarkRepliesReadAsync(int messageId, bool fromAdmin, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            return dbContext.ContactReplies
                .Where(r => r.ContactMessageId == messageId && r.IsFromAdmin == fromAdmin && r.ReadAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(r => r.ReadAt, now), ct);
        }

        public async Task<Dictionary<ContactMessageStatus, int>> GetCountsAsync(CancellationToken ct = default)
        {
            var groups = await dbContext.ContactMessages.AsNoTracking()
                .GroupBy(m => m.Status)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToListAsync(ct);
            return groups.ToDictionary(g => g.Key, g => g.Count);
        }

        public Task<int> CountByUserSinceAsync(int userId, DateTime since, CancellationToken ct = default)
        {
            return dbContext.ContactMessages.CountAsync(m => m.UserId == userId && m.CreatedAt >= since, ct);
        }

        public Task<int> CountRepliesBySenderSinceAsync(int userId, DateTime since, CancellationToken ct = default)
        {
            return dbContext.ContactReplies.CountAsync(r => r.SenderId == userId && r.CreatedAt >= since, ct);
        }

        public Task<int> CompleteAsync()
        {
            return dbContext.SaveChangesAsync();
        }
    }
}
