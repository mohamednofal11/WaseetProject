using Microsoft.EntityFrameworkCore;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.DAL.Repository.Classes
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly WaseetDbContext dbContext;

        public NotificationRepository(WaseetDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public void Add(Notification notification)
        {
            dbContext.Notifications.Add(notification);
        }

        public Task<int> CountUnreadAsync(int userId, CancellationToken ct = default)
        {
            return dbContext.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead, ct);
        }

        public Task<List<Notification>> GetForUserAsync(int userId, int take, CancellationToken ct = default)
        {
            return dbContext.Notifications.AsNoTracking()
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ThenByDescending(n => n.Id)
                .Take(take)
                .ToListAsync(ct);
        }

        public Task<Notification?> GetForUserByIdAsync(int id, int userId, CancellationToken ct = default)
        {
            return dbContext.Notifications
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId, ct);
        }

        public Task<int> MarkAllAsReadAsync(int userId, CancellationToken ct = default)
        {
           
            return dbContext.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true), ct);
        }

        public void Discard(Notification notification)
        {
            dbContext.Entry(notification).State = EntityState.Detached;
        }

        public Task<List<int>> GetActiveAdminIdsAsync(CancellationToken ct = default)
        {
            return dbContext.Users
                .Where(u => u.Role.Name == "admin" && u.IsActive && !u.IsBanned)
                .Select(u => u.Id)
                .ToListAsync(ct);
        }

        public Task<int> CompleteAsync()
        {
            return dbContext.SaveChangesAsync();
        }
    }
}