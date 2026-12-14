using Microsoft.EntityFrameworkCore;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.DAL.Repository.Classes
{
    public class ReportRepository : IReportRepository
    {
        private readonly WaseetDbContext dbContext;

        public ReportRepository(WaseetDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public void Add(Report report)
        {
            dbContext.Reports.Add(report);
        }

        public Task<Report?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return dbContext.Reports.FirstOrDefaultAsync(r => r.Id == id, ct);
        }

        public Task<List<Report>> GetListAsync(ReportStatus? status, int take, CancellationToken ct = default)
        {
            var query = dbContext.Reports.AsNoTracking()
                .Include(r => r.Reporter)
                .Include(r => r.Property)
                .Include(r => r.ReportedUser)
                .AsQueryable();
            if (status.HasValue)
            {
                var s = status.Value;
                query = query.Where(r => r.Status == s);
            }
            return query
                .OrderBy(r => r.Status).ThenByDescending(r => r.CreatedAt)
                .Take(take)
                .ToListAsync(ct);
        }

        public Task<Dictionary<ReportStatus, int>> GetCountsAsync(CancellationToken ct = default)
        {
            return dbContext.Reports
                .GroupBy(r => r.Status)
                .ToDictionaryAsync(g => g.Key, g => g.Count(), ct);
        }

        public Task<int> CountRecentAsync(int reporterId, DateTime since, CancellationToken ct = default)
        {
            return dbContext.Reports.CountAsync(r => r.ReporterId == reporterId && r.CreatedAt >= since, ct);
        }

        public Task<int> CompleteAsync()
        {
            return dbContext.SaveChangesAsync();
        }
    }
}
