using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.DAL.Repository.Interfaces
{
    public interface IReportRepository
    {
        void Add(Report report);
        Task<Report?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<List<Report>> GetListAsync(ReportStatus? status, int take, CancellationToken ct = default);
        Task<Dictionary<ReportStatus, int>> GetCountsAsync(CancellationToken ct = default);
        Task<int> CountRecentAsync(int reporterId, DateTime since, CancellationToken ct = default);
        Task<int> CompleteAsync();
    }
}
