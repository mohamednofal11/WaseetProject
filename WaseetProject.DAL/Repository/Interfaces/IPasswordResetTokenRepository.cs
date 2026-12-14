using WaseetProject.DAL.Entities;

namespace WaseetProject.DAL.Repository.Interfaces
{
    public interface IPasswordResetTokenRepository
    {
        void Add(PasswordResetToken token);

        Task<int> CountSinceAsync(int userId, DateTime since, CancellationToken ct = default);

        Task<PasswordResetToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default);

        Task<int> InvalidateAllForUserAsync(int userId, CancellationToken ct = default);

        Task<int> CompleteAsync();
    }
}