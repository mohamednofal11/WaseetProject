using WaseetProject.DAL.Entities;

namespace WaseetProject.DAL.Repository.Interfaces
{
    public interface INotificationRepository
    {
        
        void Add(Notification notification);

       
        Task<int> CountUnreadAsync(int userId, CancellationToken ct = default);  

       Task<List<Notification>> GetForUserAsync(int userId, int take, CancellationToken ct = default);

  
        Task<Notification?> GetForUserByIdAsync(int id, int userId, CancellationToken ct = default);

       
        Task<int> MarkAllAsReadAsync(int userId, CancellationToken ct = default);

        void Discard(Notification notification);

        Task<List<int>> GetActiveAdminIdsAsync(CancellationToken ct = default);

        Task<int> CompleteAsync();
    }
}