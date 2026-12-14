using Microsoft.EntityFrameworkCore;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.DAL.Repository.Classes
{
    public class AdminRepository : IAdminRepository
    {
        private static readonly string[] VerifiableRoles = { "broker", "agency" };

        private readonly WaseetDbContext dbContext;

        public AdminRepository(WaseetDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public Task<Dictionary<string, int>> CountUsersByRoleAsync(CancellationToken ct = default)
        {
            return dbContext.Users
                .GroupBy(u => u.Role.Name)
                .ToDictionaryAsync(g => g.Key, g => g.Count(), ct);
        }

        public Task<int> CountBannedAsync(CancellationToken ct = default)
        {
            return dbContext.Users.CountAsync(u => u.IsBanned, ct);
        }

        public Task<int> CountPendingListingsAsync(CancellationToken ct = default)
        {
            return dbContext.Properties.CountAsync(p => p.Status == PropertyStatus.Pending && p.UpdatedAt == null, ct);
        }

        public Task<int> CountPendingEditsAsync(CancellationToken ct = default)
        {
            return dbContext.Properties.CountAsync(p => p.Status == PropertyStatus.Pending && p.UpdatedAt != null, ct);
        }

        public Task<int> CountVerificationRequestsAsync(CancellationToken ct = default)
        {
            return VerificationQuery().CountAsync(ct);
        }

        public Task<int> CountOpenReportsAsync(CancellationToken ct = default)
        {
            return dbContext.Reports.CountAsync(r => r.Status == ReportStatus.New, ct);
        }

        public Task<int> CountCompaniesAsync(bool? isApproved, CancellationToken ct = default)
        {
            var query = dbContext.Companies.AsQueryable();
            if (isApproved.HasValue)
            {
                var v = isApproved.Value;
                query = query.Where(c => c.IsApproved == v);
            }
            return query.CountAsync(ct);
        }

        public async Task<(int Count, decimal Total)> GetPaidTotalsAsync(CancellationToken ct = default)
        {
            var paid = dbContext.Payments.Where(p => p.Status == PaymentStatus.Paid);
            var count = await paid.CountAsync(ct);
            var total = count == 0 ? 0m : await paid.SumAsync(p => p.Amount, ct);
            return (count, total);
        }

        public async Task<decimal> GetPlatformProfitAsync(CancellationToken ct = default)
        {
            return await dbContext.Payments.Where(p => p.Status == PaymentStatus.Paid).SumAsync(p => (decimal?)p.CommissionAmount, ct) ?? 0m;
        }

        public Task<int> CountNewContactMessagesAsync(CancellationToken ct = default)
        {
            return dbContext.ContactMessages.CountAsync(m => m.Status == ContactMessageStatus.New || m.Replies.Any(r => !r.IsFromAdmin && r.ReadAt == null), ct);
        }

        public Task<List<Property>> GetPendingEditsAsync(int take, CancellationToken ct = default)
        {
            return dbContext.Properties.AsNoTracking()
                .Include(p => p.User)
                .Include(p => p.PropertyType)
                .Include(p => p.Area)
                .Where(p => p.Status == PropertyStatus.Pending && p.UpdatedAt != null)
                .OrderBy(p => p.UpdatedAt)
                .Take(take)
                .ToListAsync(ct);
        }

        public Task<List<User>> GetVerificationRequestsAsync(int take, CancellationToken ct = default)
        {
            return VerificationQuery().AsNoTracking()
                .Include(u => u.Role)
                .Include(u => u.BrokerProfile).ThenInclude(b => b!.Company)
                .OrderBy(u => u.CreatedAt)
                .Take(take)
                .ToListAsync(ct);
        }

        public Task<List<AdminCompanyRow>> GetCompaniesAsync(string? search, CancellationToken ct = default)
        {
            var query = dbContext.Companies.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(c => c.Name.Contains(term) || (c.Address != null && c.Address.Contains(term)));
            }

            return query
                .OrderBy(c => c.IsApproved).ThenBy(c => c.Name)
                .Select(c => new AdminCompanyRow
                {
                    Id = c.Id,
                    Name = c.Name,
                    Phone = c.Phone,
                    Address = c.Address,
                    IsApproved = c.IsApproved,
                    OwnerUserId = c.brokerProfiles.Where(b => b.User.Role.Name == "agency").Select(b => (int?)b.UserId).FirstOrDefault(),
                    OwnerName = c.brokerProfiles.Where(b => b.User.Role.Name == "agency").Select(b => b.User.FullName).FirstOrDefault(),
                    OwnerEmail = c.brokerProfiles.Where(b => b.User.Role.Name == "agency").Select(b => b.User.Email).FirstOrDefault(),
                    AgentsCount = c.brokerProfiles.Count(b => b.User.Role.Name == "agent"),
                    ListingsCount = dbContext.Properties.Count(p => p.User.BrokerProfile != null && p.User.BrokerProfile.CompanyId == c.Id),
                })
                .ToListAsync(ct);
        }

        public Task<List<int>> GetActiveAdminIdsAsync(CancellationToken ct = default)
        {
            return dbContext.Users
                .Where(u => u.Role.Name == "admin" && u.IsActive && !u.IsBanned)
                .Select(u => u.Id)
                .ToListAsync(ct);
        }

        private IQueryable<User> VerificationQuery()
        {
            return dbContext.Users.Where(u => VerifiableRoles.Contains(u.Role.Name) && !u.IsVerified && u.IsActive && !u.IsBanned);
        }
    }
}
