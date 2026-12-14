using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.NotificationViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    public interface INotificationService
    {
       
        Task CreateAsync(int userId, string type, string title, string? body = null, string? targetUrl = null, CancellationToken ct = default);

        Task NotifyAdminsAsync(string type, string title, string? body = null, string? targetUrl = null, CancellationToken ct = default);

  
        Task<int> GetUnreadCountAsync(int userId, CancellationToken ct = default);

        Task<NotificationsListViewModel> GetForUserAsync(int userId, CancellationToken ct = default);

       
        Task<ServiceResult<string?>> MarkAsReadAsync(int userId, int notificationId, CancellationToken ct = default);

       
        Task MarkAllAsReadAsync(int userId, CancellationToken ct = default);
    }
}