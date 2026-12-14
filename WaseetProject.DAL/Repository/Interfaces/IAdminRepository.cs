using WaseetProject.DAL.Entities;

namespace WaseetProject.DAL.Repository.Interfaces
{
    public class AdminCompanyRow
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public bool IsApproved { get; set; }
        public int? OwnerUserId { get; set; }
        public string? OwnerName { get; set; }
        public string? OwnerEmail { get; set; }
        public int AgentsCount { get; set; }
        public int ListingsCount { get; set; }
    }

    public interface IAdminRepository
    {
        Task<Dictionary<string, int>> CountUsersByRoleAsync(CancellationToken ct = default);
        Task<int> CountBannedAsync(CancellationToken ct = default);
        Task<int> CountPendingListingsAsync(CancellationToken ct = default);
        Task<int> CountPendingEditsAsync(CancellationToken ct = default);
        Task<int> CountVerificationRequestsAsync(CancellationToken ct = default);
        Task<int> CountOpenReportsAsync(CancellationToken ct = default);
        Task<int> CountCompaniesAsync(bool? isApproved, CancellationToken ct = default);
        Task<(int Count, decimal Total)> GetPaidTotalsAsync(CancellationToken ct = default);
        Task<decimal> GetPlatformProfitAsync(CancellationToken ct = default);
        Task<int> CountNewContactMessagesAsync(CancellationToken ct = default);
        Task<List<Property>> GetPendingEditsAsync(int take, CancellationToken ct = default);
        Task<List<User>> GetVerificationRequestsAsync(int take, CancellationToken ct = default);
        Task<List<AdminCompanyRow>> GetCompaniesAsync(string? search, CancellationToken ct = default);
        Task<List<int>> GetActiveAdminIdsAsync(CancellationToken ct = default);
    }
}
