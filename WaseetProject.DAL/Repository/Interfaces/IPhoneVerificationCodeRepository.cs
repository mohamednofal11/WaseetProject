using WaseetProject.DAL.Entities;

namespace WaseetProject.DAL.Repository.Interfaces
{
    public interface IPhoneVerificationCodeRepository
    {
        void Add(PhoneVerificationCode code);

        Task<PhoneVerificationCode?> GetLatestUnusedAsync(int userId, CancellationToken ct = default);

        Task<DateTime?> GetLastSentAtAsync(int userId, CancellationToken ct = default);

        Task<int> CountSinceAsync(int userId, DateTime since, CancellationToken ct = default);

        Task<int> InvalidateAllForUserAsync(int userId, CancellationToken ct = default);

        Task<int> CompleteAsync();
    }
}