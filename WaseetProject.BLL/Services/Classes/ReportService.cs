using WaseetProject.BLL.Common;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.PropertyViewModel;
using WaseetProject.BLL.ViewModels.ReportViewModel;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.BLL.Services.Classes
{
    public class ReportService : IReportService
    {
        public static readonly string[] Reasons =
        {
            "معلومات أو سعر غير صحيح",
            "العقار غير متاح أو مكرر",
            "صور مضللة أو غير مناسبة",
            "احتيال أو طلب فلوس مقدمًا",
            "سلوك غير لائق من المعلن",
            "سبب آخر",
        };

        private const int MaxPerHour = 5;
        private const int ListLimit = 300;

        private readonly IReportRepository reports;
        private readonly IPropertyRepository properties;
        private readonly IUserRepository users;
        private readonly INotificationService notifications;
        private readonly IAdminPropertyService adminProperties;

        public ReportService(IReportRepository _reports, IPropertyRepository _properties, IUserRepository _users,
            INotificationService _notifications, IAdminPropertyService _adminProperties)
        {
            adminProperties = _adminProperties;
            reports = _reports;
            properties = _properties;
            users = _users;
            notifications = _notifications;
        }

        public async Task<ServiceResult> CreateAsync(int reporterId, CreateReportViewModel model, CancellationToken ct = default)
        {
            var reason = model.Reason?.Trim() ?? "";
            if (!Reasons.Contains(reason))
                return ServiceResult.Fail(ServiceErrorKind.Validation, "اختر سبب البلاغ.");
            var details = InputNormalizer.NullIfBlank(model.Details);
            if (details is { Length: > 500 })
                return ServiceResult.Fail(ServiceErrorKind.Validation, "التفاصيل لا تزيد عن 500 حرف.");

            var property = await properties.GetById(model.PropertyId, ct);
            if (property is null || !await properties.IsPublicAsync(model.PropertyId, ct))
                return ServiceResult.Fail(ServiceErrorKind.NotFound, "العقار غير موجود.");
            if (property.UserId == reporterId)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "مينفعش تبلّغ عن إعلانك.");

            if (await reports.CountRecentAsync(reporterId, DateTime.Now.AddHours(-1), ct) >= MaxPerHour)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "بعت بلاغات كتير في وقت قصير. جرّب تاني بعد شوية.");

            reports.Add(new Report
            {
                ReporterId = reporterId,
                PropertyId = property.Id,
                ReportedUserId = property.UserId,
                Reason = reason,
                Details = details,
                Status = ReportStatus.New,
                CreatedAt = DateTime.Now,
            });
            await reports.CompleteAsync();

            await notifications.NotifyAdminsAsync(NotificationTypes.ReportSubmitted,
                "بلاغ جديد", $"بلاغ على إعلان «{property.Title}»: {reason}", "/Admin/Reports", ct);

            return ServiceResult.Ok();
        }

        public async Task<AdminReportsViewModel> GetListAsync(ReportStatus? status, CancellationToken ct = default)
        {
            if (status.HasValue && !Enum.IsDefined(status.Value)) status = null;

            var items = await reports.GetListAsync(status, ListLimit, ct);
            var counts = await reports.GetCountsAsync(ct);

            return new AdminReportsViewModel
            {
                Status = status,
                NewCount = counts.TryGetValue(ReportStatus.New, out var n) ? n : 0,
                ResolvedCount = counts.TryGetValue(ReportStatus.Resolved, out var r) ? r : 0,
                Items = items.Select(x => new ReportItemViewModel
                {
                    Id = x.Id,
                    Reason = x.Reason,
                    Details = x.Details,
                    Status = x.Status,
                    CreatedAt = x.CreatedAt,
                    ResolvedAt = x.ResolvedAt,
                    ReporterName = x.Reporter?.FullName ?? "",
                    PropertyId = x.PropertyId,
                    PropertyTitle = x.Property?.Title,
                    PropertyStatus = x.Property?.Status,
                    ReportedUserId = x.ReportedUserId,
                    ReportedUserName = x.ReportedUser?.FullName,
                }).ToList(),
            };
        }

        public async Task<ServiceResult> ResolveAsync(int adminId, int reportId, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync(users, adminId, ct);
            if (denied is not null) return denied;

            var report = await reports.GetByIdAsync(reportId, ct);
            if (report is null)
                return ServiceResult.Fail(ServiceErrorKind.NotFound, "البلاغ غير موجود.");
            if (report.Status == ReportStatus.Resolved)
                return ServiceResult.Fail(ServiceErrorKind.Conflict, "البلاغ اتحل بالفعل.");

            report.Status = ReportStatus.Resolved;
            report.ResolvedAt = DateTime.Now;
            report.ResolvedByUserId = adminId;
            await reports.CompleteAsync();

            await notifications.CreateAsync(report.ReporterId, NotificationTypes.ReportResolved,
                "تمت مراجعة بلاغك", "شكرًا لمساعدتك. فريق وسيط راجع البلاغ واتخذ الإجراء المناسب.", null, ct);

            return ServiceResult.Ok();
        }

        public async Task<ServiceResult<string>> SuspendListingAsync(int adminId, int reportId, string? reason, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync<string>(users, adminId, ct);
            if (denied is not null) return denied;

            var report = await reports.GetByIdAsync(reportId, ct);
            if (report is null)
                return ServiceResult<string>.Fail(ServiceErrorKind.NotFound, "البلاغ غير موجود.");
            if (report.PropertyId is not int propertyId)
                return ServiceResult<string>.Fail(ServiceErrorKind.Validation, "البلاغ ده مش على إعلان.");

            var property = await properties.GetById(propertyId, ct);
            if (property is null)
                return ServiceResult<string>.Fail(ServiceErrorKind.NotFound, "الإعلان غير موجود.");
            if (property.Status == PropertyStatus.Suspended)
                return ServiceResult<string>.Fail(ServiceErrorKind.Conflict, "الإعلان موقوف بالفعل.");

            var decided = await adminProperties.DecideAsync(adminId, propertyId, ListingDecision.Suspend, reason, ct);
            if (!decided.Succeeded)
                return ServiceResult<string>.Fail(decided.Kind, decided.Error!);

            if (report.Status != ReportStatus.Resolved)
            {
                report.Status = ReportStatus.Resolved;
                report.ResolvedAt = DateTime.Now;
                report.ResolvedByUserId = adminId;
                await reports.CompleteAsync();
            }

            await notifications.CreateAsync(report.ReporterId, NotificationTypes.ReportResolved,
                "تمت مراجعة بلاغك", $"شكرًا لمساعدتك. الإدارة راجعت بلاغك وتم إيقاف إعلان «{property.Title}».", null, ct);

            return ServiceResult<string>.Ok($"تم إيقاف إعلان «{property.Title}» وتعليم البلاغ كمحلول.");
        }
    }
}
