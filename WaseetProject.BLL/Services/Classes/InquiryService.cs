using WaseetProject.BLL.Common;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.InquiryViewModel;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.BLL.Services.Classes
{
    public class InquiryService : IInquiryService
    {
        private const int MaxPerHour = 5;
        private const int InboxSize = 100;

        private readonly IInquiryRepository inquiries;
        private readonly IPropertyRepository properties;
        private readonly INotificationService notifications;

        public InquiryService(IInquiryRepository _inquiries, IPropertyRepository _properties, INotificationService _notifications)
        {
            inquiries = _inquiries;
            properties = _properties;
            notifications = _notifications;
        }

        public async Task<ServiceResult> SendAsync(int senderId, SendInquiryViewModel model, CancellationToken ct = default)
        {
            var message = model.Message?.Trim() ?? string.Empty;
            if (message.Length < 5 || message.Length > 1000)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "الرسالة لازم تكون من 5 لـ 1000 حرف.");

            var property = await properties.GetById(model.PropertyId, ct);
            if (property is null || !await properties.IsPublicAsync(model.PropertyId, ct))
                return ServiceResult.Fail(ServiceErrorKind.NotFound, "العقار غير موجود أو غير متاح حاليًا.");

            if (property.UserId == senderId)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "مينفعش تبعت رسالة على إعلانك.");

            var sentLastHour = await inquiries.CountSentSinceAsync(senderId, DateTime.Now.AddHours(-1), ct);
            if (sentLastHour >= MaxPerHour)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "بعت رسايل كتير في وقت قصير. جرّب تاني بعد شوية.");

            inquiries.Add(new Inquiry
            {
                SenderId = senderId,
                ReceiverId = property.UserId,
                PropertyId = property.Id,
                Message = message,
                Status = InquiryStatus.New,
                CreatedAt = DateTime.Now,
            });
            await inquiries.CompleteAsync();

            await notifications.CreateAsync(
                property.UserId,
                NotificationTypes.InquiryReceived,
                "رسالة جديدة على إعلانك",
                $"عن: {property.Title}",
                "/Inquiries",
                ct);

            return ServiceResult.Ok();
        }

        public async Task<InquiriesInboxViewModel> GetInboxAsync(int receiverId, InquiryStatus? status, CancellationToken ct = default)
        {
            if (status.HasValue && !Enum.IsDefined(status.Value))
                status = null;

            var items = await inquiries.GetReceivedAsync(receiverId, status, InboxSize, ct);
            var counts = await inquiries.GetReceivedCountsAsync(receiverId, ct);

            return new InquiriesInboxViewModel
            {
                Items = items.Select(i => new InquiryItemViewModel
                {
                    Id = i.Id,
                    Message = i.Message,
                    Status = i.Status,
                    CreatedAt = i.CreatedAt,
                    SenderName = i.Sender.FullName,
                    SenderPhone = i.Sender.Phone,
                    SenderEmail = i.Sender.Email,
                    PropertyId = i.PropertyId,
                    PropertyTitle = i.Property.Title,
                }).ToList(),
                Status = status,
                Counts = counts,
                AllCount = counts.Values.Sum(),
            };
        }

        public async Task<ServiceResult> SetStatusAsync(int receiverId, int inquiryId, InquiryStatus status, CancellationToken ct = default)
        {
            if (!Enum.IsDefined(status))
                return ServiceResult.Fail(ServiceErrorKind.Validation, "الحالة غير صحيحة.");

            var inquiry = await inquiries.GetReceivedByIdAsync(inquiryId, receiverId, ct);
            if (inquiry is null)
                return ServiceResult.Fail(ServiceErrorKind.NotFound, "الرسالة غير موجودة.");

            if (inquiry.Status != status)
            {
                inquiry.Status = status;
                await inquiries.CompleteAsync();
            }

            return ServiceResult.Ok();
        }
    }
}