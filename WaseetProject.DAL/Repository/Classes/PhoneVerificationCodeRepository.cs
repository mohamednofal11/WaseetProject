using Microsoft.EntityFrameworkCore;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.DAL.Repository.Classes
{
    public class PhoneVerificationCodeRepository : IPhoneVerificationCodeRepository
    {
        private readonly WaseetDbContext dbContext;

        public PhoneVerificationCodeRepository(WaseetDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public void Add(PhoneVerificationCode code)
        {
            dbContext.PhoneVerificationCodes.Add(code);
        }

        public Task<PhoneVerificationCode?> GetLatestUnusedAsync(int userId, CancellationToken ct = default)
        {
            return dbContext.PhoneVerificationCodes
                .Include(c => c.User)
                .Where(c => c.UserId == userId && c.UsedAt == null)
                .OrderByDescending(c => c.CreatedAt)
                .ThenByDescending(c => c.Id)
                .FirstOrDefaultAsync(ct);
        }

        public Task<DateTime?> GetLastSentAtAsync(int userId, CancellationToken ct = default)
        {
            return dbContext.PhoneVerificationCodes
                .Where(c => c.UserId == userId)
                .MaxAsync(c => (DateTime?)c.CreatedAt, ct);
        }

        public Task<int> CountSinceAsync(int userId, DateTime since, CancellationToken ct = default)
        {
            return dbContext.PhoneVerificationCodes.CountAsync(c => c.UserId == userId && c.CreatedAt >= since, ct);
        }

        public Task<int> InvalidateAllForUserAsync(int userId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            return dbContext.PhoneVerificationCodes
                .Where(c => c.UserId == userId && c.UsedAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.UsedAt, now), ct);
        }

        public Task<int> CompleteAsync()
        {
            return dbContext.SaveChangesAsync();
        }
    }
}