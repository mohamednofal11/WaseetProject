using WaseetProject.DAL.Entities;

namespace WaseetProject.DAL.Repository.Interfaces
{
    public interface IPaymentRepository
    {
        void Add(Payment payment);
        Task<bool> HasPaidAsync(int propertyId, CancellationToken ct = default);
        Task<bool> ReferenceExistsAsync(string reference, CancellationToken ct = default);
        Task<Payment?> GetByReferenceAsync(string reference, CancellationToken ct = default);
        Task<Payment?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<List<Payment>> GetByBuyerAsync(int buyerId, CancellationToken ct = default);
        Task<List<Payment>> GetPaidForSellerAsync(int sellerId, CancellationToken ct = default);
        Task<List<Payment>> GetAllAsync(int take, CancellationToken ct = default);
        Task<int> CompleteAsync();
    }
}
