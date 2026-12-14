using Microsoft.EntityFrameworkCore;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.DAL.Repository.Classes
{
    public class ChatRepository : IChatRepository
    {
        private readonly WaseetDbContext dbContext;

        public ChatRepository(WaseetDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public Task<Inquiry?> GetChatAsync(int id, CancellationToken ct = default)
        {
            return dbContext.Inquiries
                .Include(i => i.Property)
                .FirstOrDefaultAsync(i => i.Id == id && i.IsChat, ct);
        }

        public Task<Inquiry?> FindChatAsync(int propertyId, int senderId, CancellationToken ct = default)
        {
            return dbContext.Inquiries
                .FirstOrDefaultAsync(i => i.IsChat && i.PropertyId == propertyId && i.SenderId == senderId, ct);
        }

        public async Task<List<ChatConversationRow>> GetConversationsAsync(int userId, CancellationToken ct = default)
        {
            var rows = await dbContext.Inquiries.AsNoTracking()
                .Where(i => i.IsChat && (i.SenderId == userId || i.ReceiverId == userId))
                .Select(i => new ChatConversationRow
                {
                    Id = i.Id,
                    PropertyId = i.PropertyId,
                    PropertyTitle = i.Property.Title,
                    SenderId = i.SenderId,
                    ReceiverId = i.ReceiverId,
                    CreatedAt = i.CreatedAt,
                    LastBody = i.Messages.OrderByDescending(m => m.Id).Select(m => m.Body).FirstOrDefault(),
                    LastAt = i.Messages.OrderByDescending(m => m.Id).Select(m => (DateTime?)m.CreatedAt).FirstOrDefault(),
                    UnreadCount = i.Messages.Count(m => m.SenderId != userId && m.ReadAt == null),
                })
                .ToListAsync(ct);

            return rows.OrderByDescending(r => r.LastAt ?? r.CreatedAt).ToList();
        }

        public Task<List<InquiryMessage>> GetMessagesAsync(int inquiryId, int afterId, int take, CancellationToken ct = default)
        {
            return dbContext.InquiryMessages.AsNoTracking()
                .Where(m => m.InquiryId == inquiryId && m.Id > afterId)
                .OrderBy(m => m.Id)
                .Take(take)
                .ToListAsync(ct);
        }

        public Task<int> MarkReadAsync(int inquiryId, int readerId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            return dbContext.InquiryMessages
                .Where(m => m.InquiryId == inquiryId && m.SenderId != readerId && m.ReadAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.ReadAt, now), ct);
        }

        public Task<int> CountSentSinceAsync(int senderId, DateTime since, CancellationToken ct = default)
        {
            return dbContext.InquiryMessages.CountAsync(m => m.SenderId == senderId && m.CreatedAt >= since, ct);
        }

        public Task<int> CountUnreadAsync(int userId, CancellationToken ct = default)
        {
            return dbContext.InquiryMessages.CountAsync(m =>
                m.ReadAt == null && m.SenderId != userId && m.Inquiry.IsChat &&
                (m.Inquiry.SenderId == userId || m.Inquiry.ReceiverId == userId), ct);
        }

        public void AddInquiry(Inquiry inquiry)
        {
            dbContext.Inquiries.Add(inquiry);
        }

        public void AddMessage(InquiryMessage message)
        {
            dbContext.InquiryMessages.Add(message);
        }

        public Task<int> CompleteAsync()
        {
            return dbContext.SaveChangesAsync();
        }
    }
}
