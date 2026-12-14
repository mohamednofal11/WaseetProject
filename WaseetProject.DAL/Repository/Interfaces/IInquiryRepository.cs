using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.DAL.Repository.Interfaces
{
    public interface IInquiryRepository
    {
        void Add(Inquiry inquiry);

        Task<int> CountSentSinceAsync(int senderId, DateTime since, CancellationToken ct = default);

        Task<List<Inquiry>> GetReceivedAsync(int receiverId, InquiryStatus? status, int take, CancellationToken ct = default);

        Task<Dictionary<InquiryStatus, int>> GetReceivedCountsAsync(int receiverId, CancellationToken ct = default);

        Task<Inquiry?> GetReceivedByIdAsync(int id, int receiverId, CancellationToken ct = default);

        Task<int> CompleteAsync();
    }
}