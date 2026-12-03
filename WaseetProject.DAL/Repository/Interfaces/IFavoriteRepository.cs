using WaseetProject.DAL.Entities;

namespace WaseetProject.DAL.Repository.Interfaces
{
    public interface IFavoriteRepository
    {
        Task<bool> ExistsAsync(int userId, int propertyId, CancellationToken ct = default);
        void Add(Favorite favorite);
        Task<bool> RemoveAsync(int userId, int propertyId, CancellationToken ct = default);
        Task<HashSet<int>> GetPropertyIdsAsync(int userId, CancellationToken ct = default);
        Task<int> CountAsync(int userId, CancellationToken ct = default);

        // العقارات المحفوظة اللي لسه ينفع تتعرض للعامة، الأحدث إضافة الأول (مع كل الـ navigations للكارت)
        Task<List<Property>> GetPublicFavoritePropertiesAsync(int userId, CancellationToken ct = default);

        Task<int> CompleteAsync();
    }
}
