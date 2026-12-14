using System.Net.Mail;
using Microsoft.Extensions.Caching.Memory;
using WaseetProject.BLL.Common;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.ContactViewModel;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.BLL.Services.Classes
{
    public class ContactService : IContactService
    {
        public static readonly string[] Subjects = { "مشكلة تقنية", "بلاغ عن مستخدم", "استفسار عن الدفع", "اقتراح", "أخرى" };

        private const int MaxPerHour = 5;
        private const int PageSize = 20;
        private const int MaxReplyLength = 2000;
        private const int MaxRepliesPerMinute = 20;
        private const string NotFoundMessage = "الرسالة غير موجودة.";
        private const string RateLimited = "بعت رسايل كتير في آخر ساعة. استنى شوية وجرّب تاني.";

        private readonly IContactMessageRepository messages;
        private readonly IUserRepository users;
        private readonly INotificationService notifications;
        private readonly IMemoryCache cache;

        public ContactService(IContactMessageRepository _messages, IUserRepository _users, INotificationService _notifications, IMemoryCache _cache)
        {
            messages = _messages;
            users = _users;
            notifications = _notifications;
            cache = _cache;
        }

        public async Task<ContactFormViewModel> GetFormAsync(int? userId, CancellationToken ct = default)
        {
            var model = new ContactFormViewModel();
            if (userId is int id && await users.GetByIdWithDetailsAsync(id, ct) is { } user)
            {
                model.Name = user.FullName;
                model.Email = user.Email;
                model.IsSignedIn = true;
            }
            return model;
        }

        public async Task<ServiceResult> SendAsync(int? userId, string clientKey, ContactFormViewModel model, CancellationToken ct = default)
        {
            string name;
            string email;
            User? user = null;
            if (userId is int id)
            {
                user = await users.GetByIdWithDetailsAsync(id, ct);
                if (user is null) return ServiceResult.Fail(ServiceErrorKind.Unauthorized, "سجّل دخولك تاني.");
                name = user.FullName;
                email = user.Email;
            }
            else
            {
                name = model.Name?.Trim() ?? string.Empty;
                email = model.Email?.Trim() ?? string.Empty;
                if (name.Length < 2) return ServiceResult.Fail(ServiceErrorKind.Validation, "اكتب اسمك.");
                if (name.Length > 100) return ServiceResult.Fail(ServiceErrorKind.Validation, "الاسم لا يزيد عن 100 حرف.");
                if (!IsEmail(email)) return ServiceResult.Fail(ServiceErrorKind.Validation, "أدخل بريدًا إلكترونيًا صحيحًا.");
                email = InputNormalizer.Email(email);
            }

            var subject = model.Subject?.Trim() ?? string.Empty;
            if (!Subjects.Contains(subject))
                return ServiceResult.Fail(ServiceErrorKind.Validation, "اختار الموضوع من القائمة.");

            var body = model.Body?.Trim() ?? string.Empty;
            if (body.Length < 20 || body.Length > 2000)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "وصف المشكلة لازم يكون من 20 إلى 2000 حرف.");

            if (user is not null)
            {
                if (await messages.CountByUserSinceAsync(user.Id, DateTime.Now.AddHours(-1), ct) >= MaxPerHour)
                    return ServiceResult.Fail(ServiceErrorKind.Validation, RateLimited);
            }
            if (!TakeSlot("contact:" + (user is not null ? "u:" + user.Id : "ip:" + clientKey)))
                return ServiceResult.Fail(ServiceErrorKind.Validation, RateLimited);

            var message = new ContactMessage
            {
                UserId = user?.Id,
                Name = name,
                Email = email,
                Subject = subject,
                Body = body,
                Status = ContactMessageStatus.New,
                CreatedAt = DateTime.Now,
            };
            messages.Add(message);
            await messages.CompleteAsync();

            await notifications.NotifyAdminsAsync(NotificationTypes.ContactReceived,
                "رسالة تواصل جديدة", $"{subject}: من {name}", $"/Admin/ContactMessages/{message.Id}", ct);

            return ServiceResult.Ok();
        }

        public async Task<ServiceResult<ContactMessagesPageViewModel>> GetListAsync(int adminId, ContactMessageStatus? status, int page, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync<ContactMessagesPageViewModel>(users, adminId, ct);
            if (denied is not null) return denied;

            page = Math.Max(1, page);
            var found = await messages.GetPageAsync(status, page, PageSize, ct);
            var counts = await messages.GetCountsAsync(ct);
            var unread = await messages.CountUnreadRepliesAsync(found.Items.Select(m => m.Id), false, ct);

            return ServiceResult<ContactMessagesPageViewModel>.Ok(new ContactMessagesPageViewModel
            {
                Items = found.Items.Select(m => { var item = ToItem(m); item.UnreadReplies = unread.GetValueOrDefault(m.Id); return item; }).ToList(),
                Status = status,
                NewCount = counts.GetValueOrDefault(ContactMessageStatus.New),
                InProgressCount = counts.GetValueOrDefault(ContactMessageStatus.InProgress),
                ResolvedCount = counts.GetValueOrDefault(ContactMessageStatus.Resolved),
                TotalCount = found.TotalCount,
                Page = page,
                PageSize = PageSize,
            });
        }

        public async Task<ServiceResult<ContactMessageItemViewModel>> GetAsync(int adminId, int id, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync<ContactMessageItemViewModel>(users, adminId, ct);
            if (denied is not null) return denied;

            var message = await messages.GetWithRepliesAsync(id, ct);
            if (message is null)
                return ServiceResult<ContactMessageItemViewModel>.Fail(ServiceErrorKind.NotFound, NotFoundMessage);

            await messages.MarkRepliesReadAsync(id, false, ct);
            return ServiceResult<ContactMessageItemViewModel>.Ok(ToConversation(message, true));
        }

        public async Task<ServiceResult> ResolveAsync(int adminId, int id, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync(users, adminId, ct);
            if (denied is not null) return denied;

            var message = await messages.GetByIdAsync(id, ct);
            if (message is null)
                return ServiceResult.Fail(ServiceErrorKind.NotFound, NotFoundMessage);
            if (message.Status == ContactMessageStatus.Resolved)
                return ServiceResult.Fail(ServiceErrorKind.Conflict, "الرسالة دي اتحلت بالفعل.");

            message.Status = ContactMessageStatus.Resolved;
            message.ResolvedAt = DateTime.Now;
            message.ResolvedByUserId = adminId;
            await messages.CompleteAsync();

            if (message.UserId is int userId)
                await notifications.CreateAsync(userId, NotificationTypes.ContactResolved,
                    "تم حل مشكلتك", $"الإدارة قفلت المحادثة على رسالتك «{message.Subject}» بعد حل المشكلة. شكرًا لتواصلك مع وسيط.", $"/Support/{message.Id}", ct);

            return ServiceResult.Ok();
        }

        public async Task<ServiceResult> ReopenAsync(int adminId, int id, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync(users, adminId, ct);
            if (denied is not null) return denied;

            var message = await messages.GetByIdAsync(id, ct);
            if (message is null)
                return ServiceResult.Fail(ServiceErrorKind.NotFound, NotFoundMessage);
            if (message.Status != ContactMessageStatus.Resolved)
                return ServiceResult.Fail(ServiceErrorKind.Conflict, "المحادثة مفتوحة بالفعل.");

            message.Status = ContactMessageStatus.InProgress;
            message.ResolvedAt = null;
            message.ResolvedByUserId = null;
            await messages.CompleteAsync();

            if (message.UserId is int userId)
                await notifications.CreateAsync(userId, NotificationTypes.SupportReply,
                    "اتفتحت المحادثة تاني", $"الإدارة فتحت المحادثة على رسالتك «{message.Subject}» من جديد.", $"/Support/{message.Id}", ct);

            return ServiceResult.Ok();
        }

        public async Task<List<ContactMessageItemViewModel>> GetMineAsync(int userId, CancellationToken ct = default)
        {
            var mine = await messages.GetByUserAsync(userId, ct);
            return mine.Select(m =>
            {
                var item = ToItem(m);
                item.UnreadReplies = m.Replies.Count(r => r.IsFromAdmin && r.ReadAt == null);
                item.LastActivity = m.Replies.Count == 0 ? m.CreatedAt : m.Replies.Max(r => r.CreatedAt);
                return item;
            }).ToList();
        }

        public async Task<ServiceResult<ContactMessageItemViewModel>> GetMineByIdAsync(int userId, int id, CancellationToken ct = default)
        {
            var message = await messages.GetWithRepliesAsync(id, ct);
            if (message is null || message.UserId != userId)
                return ServiceResult<ContactMessageItemViewModel>.Fail(ServiceErrorKind.NotFound, NotFoundMessage);

            await messages.MarkRepliesReadAsync(id, true, ct);
            return ServiceResult<ContactMessageItemViewModel>.Ok(ToConversation(message, false));
        }

        public async Task<ServiceResult<SupportRepliesViewModel>> GetRepliesAfterAsync(int userId, bool asAdmin, int id, int afterId, CancellationToken ct = default)
        {
            var message = await FindForAsync(userId, asAdmin, id, ct);
            if (message is null)
                return ServiceResult<SupportRepliesViewModel>.Fail(ServiceErrorKind.NotFound, NotFoundMessage);

            var replies = await messages.GetRepliesAfterAsync(id, Math.Max(0, afterId), ct);
            if (replies.Any(r => r.IsFromAdmin != asAdmin))
                await messages.MarkRepliesReadAsync(id, !asAdmin, ct);

            return ServiceResult<SupportRepliesViewModel>.Ok(new SupportRepliesViewModel
            {
                Replies = replies.Select(r => ToReply(r, asAdmin)).ToList(),
                Closed = message.Status == ContactMessageStatus.Resolved,
            });
        }

        public async Task<ServiceResult<SupportReplyViewModel>> ReplyAsync(int userId, bool asAdmin, int id, string? body, CancellationToken ct = default)
        {
            var message = await FindForAsync(userId, asAdmin, id, ct);
            if (message is null)
                return ServiceResult<SupportReplyViewModel>.Fail(ServiceErrorKind.NotFound, NotFoundMessage);
            if (message.UserId is null)
                return ServiceResult<SupportReplyViewModel>.Fail(ServiceErrorKind.Validation, "المرسل زائر بدون حساب، تواصل معه على البريد.");
            if (message.Status == ContactMessageStatus.Resolved)
                return ServiceResult<SupportReplyViewModel>.Fail(ServiceErrorKind.Conflict, "المحادثة اتقفلت بعد حل المشكلة.");

            var text = body?.Trim() ?? string.Empty;
            if (text.Length == 0)
                return ServiceResult<SupportReplyViewModel>.Fail(ServiceErrorKind.Validation, "اكتب رسالتك الأول.");
            if (text.Length > MaxReplyLength)
                return ServiceResult<SupportReplyViewModel>.Fail(ServiceErrorKind.Validation, "الرسالة لا تزيد عن 2000 حرف.");
            if (await messages.CountRepliesBySenderSinceAsync(userId, DateTime.Now.AddMinutes(-1), ct) >= MaxRepliesPerMinute)
                return ServiceResult<SupportReplyViewModel>.Fail(ServiceErrorKind.Validation, "بتبعت رسايل كتير ورا بعض. استنى دقيقة وجرّب تاني.");

            var reply = new ContactReply
            {
                ContactMessageId = message.Id,
                SenderId = userId,
                IsFromAdmin = asAdmin,
                Body = text,
                CreatedAt = DateTime.Now,
            };
            messages.AddReply(reply);
            if (asAdmin && message.Status == ContactMessageStatus.New)
                message.Status = ContactMessageStatus.InProgress;
            await messages.CompleteAsync();

            if (asAdmin)
                await notifications.CreateAsync(message.UserId.Value, NotificationTypes.SupportReply,
                    "رد جديد من الدعم", $"الإدارة ردت على رسالتك «{message.Subject}».", $"/Support/{message.Id}", ct);
            else
                await notifications.NotifyAdminsAsync(NotificationTypes.SupportReply,
                    "رد جديد على رسالة تواصل", $"{message.Name} رد على «{message.Subject}».", $"/Admin/ContactMessages/{message.Id}", ct);

            return ServiceResult<SupportReplyViewModel>.Ok(ToReply(reply, asAdmin));
        }

        private async Task<ContactMessage?> FindForAsync(int userId, bool asAdmin, int id, CancellationToken ct)
        {
            if (asAdmin && await AdminGuard.CheckAsync(users, userId, ct) is not null) return null;
            var message = await messages.GetByIdAsync(id, ct);
            if (message is null) return null;
            if (!asAdmin && message.UserId != userId) return null;
            return message;
        }

        private static SupportReplyViewModel ToReply(ContactReply r, bool viewerIsAdmin) => new()
        {
            Id = r.Id,
            Body = r.Body,
            IsFromAdmin = r.IsFromAdmin,
            Mine = r.IsFromAdmin == viewerIsAdmin,
            CreatedAt = r.CreatedAt,
        };

        private static ContactMessageItemViewModel ToConversation(ContactMessage m, bool viewerIsAdmin)
        {
            var item = ToItem(m);
            item.Replies = m.Replies.OrderBy(r => r.Id).Select(r => ToReply(r, viewerIsAdmin)).ToList();
            return item;
        }

        private bool TakeSlot(string key)
        {
            var now = DateTime.UtcNow;
            var stamps = cache.GetOrCreate(key, entry =>
            {
                entry.SlidingExpiration = TimeSpan.FromHours(1);
                return new List<DateTime>();
            })!;
            lock (stamps)
            {
                stamps.RemoveAll(t => t <= now.AddHours(-1));
                if (stamps.Count >= MaxPerHour) return false;
                stamps.Add(now);
                return true;
            }
        }

        private static bool IsEmail(string value)
        {
            if (value.Length is < 5 or > 120) return false;
            return MailAddress.TryCreate(value, out var parsed) && parsed.Address == value;
        }

        private static ContactMessageItemViewModel ToItem(ContactMessage m) => new()
        {
            Id = m.Id,
            Name = m.Name,
            Email = m.Email,
            Subject = m.Subject,
            Body = m.Body,
            Status = m.Status,
            CreatedAt = m.CreatedAt,
            ResolvedAt = m.ResolvedAt,
            IsRegistered = m.UserId.HasValue,
            RoleName = m.User?.Role?.Name,
        };
    }
}
