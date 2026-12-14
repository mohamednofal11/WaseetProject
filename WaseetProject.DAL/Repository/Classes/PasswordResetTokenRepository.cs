using Microsoft.EntityFrameworkCore;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.DAL.Repository.Classes
{
    public class PasswordResetTokenRepository : IPasswordResetTokenRepository
    {
        private readonly WaseetDbContext dbContext;

        public PasswordResetTokenRepository(WaseetDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public void Add(PasswordResetToken token)
        {
            dbContext.PasswordResetTokens.Add(token);
        }

        public Task<int> CountSinceAsync(int userId, DateTime since, CancellationToken ct = default)
        {
            return dbContext.PasswordResetTokens.CountAsync(t => t.UserId == userId && t.CreatedAt >= since, ct);
        }

        public Task<PasswordResetToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default)
        {
            return dbContext.PasswordResetTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);
        }

        public Task<int> InvalidateAllForUserAsync(int userId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            return dbContext.PasswordResetTokens
                .Where(t => t.UserId == userId && t.UsedAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.UsedAt, now), ct);
        }

        public Task<int> CompleteAsync()
        {
            return dbContext.SaveChangesAsync();
        }
    }
}