using Microsoft.Extensions.Logging;
﻿using WaseetProject.BLL.Common;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.NotificationViewModel;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.BLL.Services.Classes
{
    public class NotificationService : INotificationService
    {
        private const int PageSize = 50;

        private readonly INotificationRepository notifications;
        private readonly ILogger<NotificationService> logger;

        public NotificationService(INotificationRepository _notifications, ILogger<NotificationService> _logger)
        {
            notifications = _notifications;
            logger = _logger;
        }

        public async Task CreateAsync(int userId, string type, string title, string? body = null, string? targetUrl = null, CancellationToken ct = default)
        {
            if (userId <= 0 || string.IsNullOrWhiteSpace(title))
                return;

            var notification = new Notification
            {
                UserId = userId,
                Type = Cut(string.IsNullOrWhiteSpace(type) ? NotificationTypes.General : type.Trim(), 50)!,
                Title = Cut(title.Trim(), 200)!,
                Body = Cut(body?.Trim(), 1000),
                TargetUrl = Cut(targetUrl?.Trim(), 500),
                IsRead = false,
                CreatedAt = DateTime.Now,
            };

            try
            {
                notifications.Add(notification);
                await notifications.CompleteAsync();
            }
            catch (Exception ex)
            {
                notifications.Discard(notification);
                logger.LogError(ex, "تعذر إنشاء إشعار من النوع {Type} للمستخدم {UserId}.", type, userId);
            }
        }

        public async Task NotifyAdminsAsync(string type, string title, string? body = null, string? targetUrl = null, CancellationToken ct = default)
        {
            List<int> adminIds;
            try
            {
                adminIds = await notifications.GetActiveAdminIdsAsync(ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "تعذر تحميل قائمة الأدمن لإرسال إشعار من النوع {Type}.", type);
                return;
            }

            foreach (var id in adminIds)
                await CreateAsync(id, type, title, body, targetUrl, ct);
        }

        public Task<int> GetUnreadCountAsync(int userId, CancellationToken ct = default)
        {
            return notifications.CountUnreadAsync(userId, ct);
        }

        public async Task<NotificationsListViewModel> GetForUserAsync(int userId, CancellationToken ct = default)
        {
            var items = await notifications.GetForUserAsync(userId, PageSize, ct);

            return new NotificationsListViewModel
            {
                Items = items.Select(n => new NotificationItemViewModel
                {
                    Id = n.Id,
                    Type = n.Type,
                    Title = n.Title,
                    Body = n.Body,
                    TargetUrl = n.TargetUrl,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt,
                }).ToList(),
                UnreadCount = await notifications.CountUnreadAsync(userId, ct),
            };
        }

        public async Task<ServiceResult<string?>> MarkAsReadAsync(int userId, int notificationId, CancellationToken ct = default)
        {
            var notification = await notifications.GetForUserByIdAsync(notificationId, userId, ct);
            if (notification is null)
                return ServiceResult<string?>.Fail(ServiceErrorKind.NotFound, "الإشعار غير موجود.");

            if (!notification.IsRead)
            {
                notification.IsRead = true;
                await notifications.CompleteAsync();
            }

            return ServiceResult<string?>.Ok(notification.TargetUrl);
        }

        public Task MarkAllAsReadAsync(int userId, CancellationToken ct = default)
        {
            return notifications.MarkAllAsReadAsync(userId, ct);
        }

        private static string? Cut(string? value, int max)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= max ? value : value[..max];
        }
    }
}