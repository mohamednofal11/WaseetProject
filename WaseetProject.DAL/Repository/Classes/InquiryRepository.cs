using Microsoft.EntityFrameworkCore;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.DAL.Repository.Classes
{
    public class InquiryRepository : IInquiryRepository
    {
        private readonly WaseetDbContext dbContext;

        public InquiryRepository(WaseetDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public void Add(Inquiry inquiry)
        {
            dbContext.Inquiries.Add(inquiry);
        }

        public Task<int> CountSentSinceAsync(int senderId, DateTime since, CancellationToken ct = default)
        {
            return dbContext.Inquiries.CountAsync(i => i.SenderId == senderId && i.CreatedAt >= since, ct);
        }

        public Task<List<Inquiry>> GetReceivedAsync(int receiverId, InquiryStatus? status, int take, CancellationToken ct = default)
        {
            var query = dbContext.Inquiries.AsNoTracking()
                .Include(i => i.Sender)
                .Include(i => i.Property)
                .Where(i => i.ReceiverId == receiverId && !i.IsChat);

            if (status.HasValue)
                query = query.Where(i => i.Status == status.Value);

            return query
                .OrderByDescending(i => i.CreatedAt)
                .ThenByDescending(i => i.Id)
                .Take(take)
                .ToListAsync(ct);
        }

        public Task<Dictionary<InquiryStatus, int>> GetReceivedCountsAsync(int receiverId, CancellationToken ct = default)
        {
            return dbContext.Inquiries
                .Where(i => i.ReceiverId == receiverId && !i.IsChat)
                .GroupBy(i => i.Status)
                .ToDictionaryAsync(g => g.Key, g => g.Count(), ct);
        }

        public Task<Inquiry?> GetReceivedByIdAsync(int id, int receiverId, CancellationToken ct = default)
        {
            return dbContext.Inquiries
                .FirstOrDefaultAsync(i => i.Id == id && i.ReceiverId == receiverId && !i.IsChat, ct);
        }

        public Task<int> CompleteAsync()
        {
            return dbContext.SaveChangesAsync();
        }
    }
}