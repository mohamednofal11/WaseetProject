using WaseetProject.BLL.Common;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.ChatViewModel;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.BLL.Services.Classes
{
    public class ChatService : IChatService
    {
        public const string OwnerLabel = "صاحب العقار";
        public const string SeekerLabel = "مهتم بالعقار";

        private const int MaxPerMinute = 20;
        private const int MaxLength = 1000;
        private const int PageSize = 200;
        private const string NotFoundMessage = "المحادثة غير موجودة.";

        private readonly IChatRepository chats;
        private readonly IPropertyRepository properties;
        private readonly INotificationService notifications;

        public ChatService(IChatRepository _chats, IPropertyRepository _properties, INotificationService _notifications)
        {
            chats = _chats;
            properties = _properties;
            notifications = _notifications;
        }

        public async Task<List<ChatListItemViewModel>> GetConversationsAsync(int userId, CancellationToken ct = default)
        {
            var rows = await chats.GetConversationsAsync(userId, ct);
            return rows.Select(r => new ChatListItemViewModel
            {
                Id = r.Id,
                PropertyId = r.PropertyId,
                PropertyTitle = r.PropertyTitle,
                OtherSideLabel = r.SenderId == userId ? OwnerLabel : SeekerLabel,
                LastMessage = r.LastBody,
                LastActivity = r.LastAt ?? r.CreatedAt,
                UnreadCount = r.UnreadCount,
            }).ToList();
        }

        public async Task<ServiceResult<int?>> FindOrCheckStartAsync(int userId, int propertyId, CancellationToken ct = default)
        {
            var existing = await chats.FindChatAsync(propertyId, userId, ct);
            if (existing is not null) return ServiceResult<int?>.Ok(existing.Id);

            var check = await CheckCanStartAsync(userId, propertyId, ct);
            return check.Succeeded ? ServiceResult<int?>.Ok(null) : ServiceResult<int?>.Fail(check.Kind, check.Error!);
        }

        public async Task<ServiceResult<ChatConversationViewModel>> GetNewConversationAsync(int userId, int propertyId, CancellationToken ct = default)
        {
            var check = await CheckCanStartAsync(userId, propertyId, ct);
            if (!check.Succeeded) return ServiceResult<ChatConversationViewModel>.Fail(check.Kind, check.Error!);

            return ServiceResult<ChatConversationViewModel>.Ok(new ChatConversationViewModel
            {
                Id = null,
                PropertyId = propertyId,
                PropertyTitle = check.Value!.Title,
                OtherSideLabel = OwnerLabel,
                IsAdvertiser = false,
            });
        }

        public async Task<ServiceResult<int>> StartAsync(int userId, int propertyId, string body, CancellationToken ct = default)
        {
            var existing = await chats.FindChatAsync(propertyId, userId, ct);
            if (existing is not null)
            {
                var sent = await SendAsync(userId, existing.Id, body, ct);
                return sent.Succeeded ? ServiceResult<int>.Ok(existing.Id) : ServiceResult<int>.Fail(sent.Kind, sent.Error!);
            }

            var clean = Clean(body, out var error);
            if (error is not null) return ServiceResult<int>.Fail(ServiceErrorKind.Validation, error);

            var check = await CheckCanStartAsync(userId, propertyId, ct);
            if (!check.Succeeded) return ServiceResult<int>.Fail(check.Kind, check.Error!);

            if (await IsRateLimitedAsync(userId, ct))
                return ServiceResult<int>.Fail(ServiceErrorKind.Validation, "بعت رسايل كتير في وقت قصير. استنى دقيقة وجرّب تاني.");

            var property = check.Value!;
            var now = DateTime.Now;
            var inquiry = new Inquiry
            {
                SenderId = userId,
                ReceiverId = property.UserId,
                PropertyId = property.Id,
                Message = clean,
                Status = InquiryStatus.New,
                CreatedAt = now,
                IsChat = true,
            };
            inquiry.Messages.Add(new InquiryMessage { SenderId = userId, Body = clean, CreatedAt = now });
            chats.AddInquiry(inquiry);
            await chats.CompleteAsync();

            await notifications.CreateAsync(property.UserId, NotificationTypes.ChatMessage,
                "محادثة جديدة على إعلانك", $"{SeekerLabel} بعت رسالة عن: {property.Title}", $"/Chat/{inquiry.Id}", ct);

            return ServiceResult<int>.Ok(inquiry.Id);
        }

        public async Task<ServiceResult<ChatConversationViewModel>> GetConversationAsync(int userId, int inquiryId, CancellationToken ct = default)
        {
            var inquiry = await chats.GetChatAsync(inquiryId, ct);
            if (inquiry is null || !IsParticipant(inquiry, userId))
                return ServiceResult<ChatConversationViewModel>.Fail(ServiceErrorKind.NotFound, NotFoundMessage);

            await chats.MarkReadAsync(inquiry.Id, userId, ct);
            var messages = await chats.GetMessagesAsync(inquiry.Id, 0, PageSize, ct);
            var isAdvertiser = inquiry.ReceiverId == userId;

            return ServiceResult<ChatConversationViewModel>.Ok(new ChatConversationViewModel
            {
                Id = inquiry.Id,
                PropertyId = inquiry.PropertyId,
                PropertyTitle = inquiry.Property.Title,
                OtherSideLabel = isAdvertiser ? SeekerLabel : OwnerLabel,
                IsAdvertiser = isAdvertiser,
                Messages = messages.Select(m => ToViewModel(m, userId)).ToList(),
            });
        }

        public async Task<ServiceResult<List<ChatMessageViewModel>>> GetMessagesAfterAsync(int userId, int inquiryId, int afterId, CancellationToken ct = default)
        {
            var inquiry = await chats.GetChatAsync(inquiryId, ct);
            if (inquiry is null || !IsParticipant(inquiry, userId))
                return ServiceResult<List<ChatMessageViewModel>>.Fail(ServiceErrorKind.NotFound, NotFoundMessage);

            var messages = await chats.GetMessagesAsync(inquiry.Id, Math.Max(0, afterId), PageSize, ct);
            if (messages.Any(m => m.SenderId != userId && m.ReadAt == null))
                await chats.MarkReadAsync(inquiry.Id, userId, ct);

            return ServiceResult<List<ChatMessageViewModel>>.Ok(messages.Select(m => ToViewModel(m, userId)).ToList());
        }

        public async Task<ServiceResult<ChatMessageViewModel>> SendAsync(int userId, int inquiryId, string body, CancellationToken ct = default)
        {
            var inquiry = await chats.GetChatAsync(inquiryId, ct);
            if (inquiry is null || !IsParticipant(inquiry, userId))
                return ServiceResult<ChatMessageViewModel>.Fail(ServiceErrorKind.NotFound, NotFoundMessage);

            var clean = Clean(body, out var error);
            if (error is not null) return ServiceResult<ChatMessageViewModel>.Fail(ServiceErrorKind.Validation, error);

            if (await IsRateLimitedAsync(userId, ct))
                return ServiceResult<ChatMessageViewModel>.Fail(ServiceErrorKind.Validation, "بعت رسايل كتير في وقت قصير. استنى دقيقة وجرّب تاني.");

            var message = new InquiryMessage
            {
                InquiryId = inquiry.Id,
                SenderId = userId,
                Body = clean,
                CreatedAt = DateTime.Now,
            };
            chats.AddMessage(message);
            if (inquiry.ReceiverId == userId && inquiry.Status != InquiryStatus.Replied)
                inquiry.Status = InquiryStatus.Replied;
            await chats.CompleteAsync();

            var senderIsAdvertiser = inquiry.ReceiverId == userId;
            var otherId = senderIsAdvertiser ? inquiry.SenderId : inquiry.ReceiverId;
            await notifications.CreateAsync(otherId, NotificationTypes.ChatMessage,
                "رسالة جديدة في محادثة",
                $"{(senderIsAdvertiser ? OwnerLabel : SeekerLabel)} بعت رسالة عن: {inquiry.Property.Title}",
                $"/Chat/{inquiry.Id}", ct);

            return ServiceResult<ChatMessageViewModel>.Ok(ToViewModel(message, userId));
        }

        public Task<int> CountUnreadAsync(int userId, CancellationToken ct = default)
        {
            return chats.CountUnreadAsync(userId, ct);
        }

        private async Task<ServiceResult<Property>> CheckCanStartAsync(int userId, int propertyId, CancellationToken ct)
        {
            var property = await properties.GetById(propertyId, ct);
            if (property is null || !await properties.IsPublicAsync(propertyId, ct))
                return ServiceResult<Property>.Fail(ServiceErrorKind.NotFound, "العقار غير موجود أو غير متاح حاليًا.");
            if (property.UserId == userId)
                return ServiceResult<Property>.Fail(ServiceErrorKind.Validation, "مينفعش تفتح محادثة على إعلانك.");
            return ServiceResult<Property>.Ok(property);
        }

        private async Task<bool> IsRateLimitedAsync(int userId, CancellationToken ct)
        {
            return await chats.CountSentSinceAsync(userId, DateTime.Now.AddMinutes(-1), ct) >= MaxPerMinute;
        }

        private static bool IsParticipant(Inquiry inquiry, int userId) => inquiry.SenderId == userId || inquiry.ReceiverId == userId;

        private static string Clean(string? body, out string? error)
        {
            error = null;
            var text = body?.Trim() ?? string.Empty;
            if (text.Length == 0) { error = "اكتب رسالتك."; return text; }
            if (text.Length > MaxLength) { error = "الرسالة لا تزيد عن 1000 حرف."; return text; }
            var masked = ContactMasker.Mask(text);
            return masked.Length > MaxLength ? masked[..MaxLength] : masked;
        }

        private static ChatMessageViewModel ToViewModel(InquiryMessage m, int userId) => new()
        {
            Id = m.Id,
            Body = m.Body,
            Mine = m.SenderId == userId,
            CreatedAt = m.CreatedAt,
        };
    }
}
