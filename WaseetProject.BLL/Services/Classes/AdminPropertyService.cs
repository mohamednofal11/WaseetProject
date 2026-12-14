using System.Globalization;
using WaseetProject.BLL.Common;
using WaseetProject.BLL.Mapping;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.PropertyViewModel;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.DAL.Repository.Criteria;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.BLL.Services.Classes
{
    public class AdminPropertyService : IAdminPropertyService
    {
        private const int MaxPageSize = 100;

        private readonly IPropertyRepository properties;
        private readonly IUserRepository users;
        private readonly INotificationService notifications;
        private readonly ILookupRepository lookups;

        private const string MyPropertiesUrl = "/Owner";

        public AdminPropertyService(IPropertyRepository _properties, IUserRepository _users, INotificationService _notifications, ILookupRepository _lookups)
        {
            lookups = _lookups;
            properties = _properties;
            users = _users;
            notifications = _notifications;
        }



        public async Task<ServiceResult<AdminPropertyListViewModel>> GetListAsync(int adminId, AdminPropertyFilterViewModel filter, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync<AdminPropertyListViewModel>(users, adminId, ct);
            if (denied is not null) return denied;

            var f = new AdminPropertyFilterViewModel
            {
                Search = InputNormalizer.NullIfBlank(filter.Search),
                Status = filter.Status,
                ListingType = filter.ListingType,
                PropertyTypeId = filter.PropertyTypeId is > 0 ? filter.PropertyTypeId : null,
                Page = Math.Max(1, filter.Page),
                PageSize = Math.Clamp(filter.PageSize, 1, MaxPageSize),
            };

            var page = await properties.GetAdminListAsync(new PropertyAdminCriteria
            {
                Search = f.Search,
                Status = f.Status,
                ListingType = f.ListingType,
                PropertyTypeId = f.PropertyTypeId,
                Page = f.Page,
                PageSize = f.PageSize,
            }, ct);

            return ServiceResult<AdminPropertyListViewModel>.Ok(new AdminPropertyListViewModel
            {
                Items = page.Items.Select(PropertyMapper.ToAdminItem).ToList(),
                TotalCount = page.TotalCount,
                Page = f.Page,
                PageSize = f.PageSize,
                Filter = f,
                StatusCounts = await properties.GetStatusCountsAsync(ct),
            });
        }

        public async Task<ServiceResult> ChangeStatusAsync(int adminId, ChangePropertyStatusViewModel model, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync(users, adminId, ct);
            if (denied is not null) return denied;

            if (model.Status is not (PropertyStatus.Available or PropertyStatus.Rejected))
                return ServiceResult.Fail(ServiceErrorKind.Validation, "الأدمن يقبل الإعلان أو يرفضه فقط.");

            var property = await properties.GetById(model.Id, ct);
            if (property is null)
                return ServiceResult.Fail(ServiceErrorKind.NotFound, "الإعلان غير موجود.");

            if (property.Status is PropertyStatus.Sold or PropertyStatus.Rented or PropertyStatus.Expired or PropertyStatus.Reserved)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "لا يمكن مراجعة إعلان بعد بيعه أو تأجيره أو انتهائه.");

            if (model.Status == PropertyStatus.Rejected && model.IsFeatured == true)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "لا يمكن تمييز إعلان مرفوض.");

            var statusChanged = property.Status != model.Status;
            var wasFeatured = property.IsFeatured;
            if (!statusChanged && model.IsFeatured is null)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "الإعلان بالفعل بهذه الحالة.");

            property.Status = model.Status;
            if (model.Status == PropertyStatus.Rejected)
                property.IsFeatured = false;
            else if (model.IsFeatured.HasValue)
                property.IsFeatured = model.IsFeatured.Value;

            await properties.CompleteAsync();

            if (statusChanged)
            {
                if (model.Status == PropertyStatus.Available)
                    await notifications.CreateAsync(property.UserId, NotificationTypes.ListingApproved,
                        "تمت الموافقة على إعلانك", $"إعلان «{property.Title}» بقى منشور للزوار.", MyPropertiesUrl, ct);
                else
                    await notifications.CreateAsync(property.UserId, NotificationTypes.ListingRejected,
                        "تم رفض إعلانك", $"إعلان «{property.Title}» اترفض. راجع بياناته وعدّله أو تواصل مع الإدارة.", MyPropertiesUrl, ct);
            }
            else if (!wasFeatured && property.IsFeatured)
                await notifications.CreateAsync(property.UserId, NotificationTypes.ListingFeatured,
                    "تم تمييز إعلانك", $"إعلان «{property.Title}» بقى من الإعلانات المميزة.", MyPropertiesUrl, ct);
            else if (wasFeatured && !property.IsFeatured)
                await notifications.CreateAsync(property.UserId, NotificationTypes.ListingFeatured,
                    "تم إلغاء تمييز إعلانك", $"إعلان «{property.Title}» مبقاش من الإعلانات المميزة.", MyPropertiesUrl, ct);

            return ServiceResult.Ok();
        }
        public async Task<ServiceResult<AdminListingDetailsViewModel>> GetDetailsAsync(int adminId, int id, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync<AdminListingDetailsViewModel>(users, adminId, ct);
            if (denied is not null) return denied;

            var p = await properties.GetAdminDetailsAsync(id, ct);
            if (p is null)
                return ServiceResult<AdminListingDetailsViewModel>.Fail(ServiceErrorKind.NotFound, "الإعلان غير موجود.");

            var model = new AdminListingDetailsViewModel
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                ListingType = p.ListingType,
                RentPeriod = p.ListingType == ListingType.Rent ? p.RentPeriod : null,
                TypeName = p.PropertyType.Name,
                CategoryName = p.PropertyType.PropertyCategory?.Name ?? "—",
                AreaName = p.Area.Name,
                Price = p.Price,
                SizeM2 = p.SizeM2,
                Bedrooms = p.Bedrooms,
                Bathrooms = p.Bathrooms,
                Floor = p.Floor,
                FinishingType = p.FinishingType,
                Status = p.Status,
                IsFeatured = p.IsFeatured,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
                AdminReason = p.AdminReason,
                AdminDecisionAt = p.AdminDecisionAt,
                Images = p.propertyImages.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).Select(i => i.Url).ToList(),
                AdvertiserId = p.UserId,
                AdvertiserName = p.User.FullName,
                AdvertiserRole = ListingLabels.Role(p.User.Role?.Name),
                AdvertiserPhone = p.User.Phone,
                AdvertiserEmail = p.User.Email,
                OfficeName = p.User.BrokerProfile?.Company?.Name,
                AdvertiserListings = await properties.CountByUserAsync(p.UserId, ct),
                AdvertiserBanned = p.User.IsBanned,
                IsEdit = p.Status == PropertyStatus.Pending && p.UpdatedAt != null,
                AllowedDecisions = AllowedDecisions(p.Status),
            };

            var old = ListingSnapshot.Parse(p.PreviousSnapshot);
            if (old is not null && model.IsEdit)
                model.Changes = await DiffAsync(old, ListingSnapshot.From(p), ct);

            return ServiceResult<AdminListingDetailsViewModel>.Ok(model);
        }

        public async Task<ServiceResult<string>> DecideAsync(int adminId, int id, ListingDecision decision, string? reason, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync<string>(users, adminId, ct);
            if (denied is not null) return denied;

            reason = InputNormalizer.NullIfBlank(reason);
            if (decision is ListingDecision.Reject or ListingDecision.Suspend && reason is null)
                return ServiceResult<string>.Fail(ServiceErrorKind.Validation, decision == ListingDecision.Reject ? "سبب الرفض مطلوب." : "سبب الإيقاف مطلوب.");
            if (reason is { Length: > 500 })
                return ServiceResult<string>.Fail(ServiceErrorKind.Validation, "السبب لا يزيد عن 500 حرف.");

            var property = await properties.GetById(id, ct);
            if (property is null)
                return ServiceResult<string>.Fail(ServiceErrorKind.NotFound, "الإعلان غير موجود.");
            if (!AllowedDecisions(property.Status).Contains(decision))
                return ServiceResult<string>.Fail(ServiceErrorKind.Conflict, "الإجراء ده مش متاح لحالة الإعلان الحالية.");

            var wasEdit = property.Status == PropertyStatus.Pending && property.UpdatedAt != null;
            property.Status = decision switch
            {
                ListingDecision.Reject => PropertyStatus.Rejected,
                ListingDecision.Suspend => PropertyStatus.Suspended,
                _ => PropertyStatus.Available,
            };
            if (property.Status != PropertyStatus.Available) property.IsFeatured = false;
            else property.PreviousSnapshot = null;
            property.AdminReason = reason;
            property.AdminDecisionAt = DateTime.Now;
            await properties.CompleteAsync();

            var title = property.Title;
            switch (decision)
            {
                case ListingDecision.Approve:
                    await notifications.CreateAsync(property.UserId, wasEdit ? NotificationTypes.EditApproved : NotificationTypes.ListingApproved,
                        wasEdit ? "تمت الموافقة على تعديلاتك" : "تمت الموافقة على إعلانك",
                        $"إعلان «{title}» بقى منشور للزوار.", MyPropertiesUrl, ct);
                    return ServiceResult<string>.Ok($"تم قبول ونشر إعلان «{title}».");
                case ListingDecision.Reject:
                    await notifications.CreateAsync(property.UserId, wasEdit ? NotificationTypes.EditRejected : NotificationTypes.ListingRejected,
                        wasEdit ? "تم رفض تعديلاتك" : "تم رفض إعلانك",
                        $"إعلان «{title}» اترفض. السبب: {reason}", MyPropertiesUrl, ct);
                    return ServiceResult<string>.Ok($"تم رفض إعلان «{title}» وإبلاغ المعلن بالسبب.");
                case ListingDecision.Suspend:
                    await notifications.CreateAsync(property.UserId, NotificationTypes.ListingSuspended,
                        "تم إيقاف إعلانك", $"إعلان «{title}» اتوقف ومبقاش ظاهر للزوار. السبب: {reason}", MyPropertiesUrl, ct);
                    return ServiceResult<string>.Ok($"تم إيقاف إعلان «{title}» وإخفاؤه من الموقع.");
                default:
                    await notifications.CreateAsync(property.UserId, NotificationTypes.ListingRepublished,
                        "تمت إعادة نشر إعلانك", $"إعلان «{title}» رجع منشور للزوار.", MyPropertiesUrl, ct);
                    return ServiceResult<string>.Ok($"تمت إعادة نشر إعلان «{title}».");
            }
        }

        public static List<ListingDecision> AllowedDecisions(PropertyStatus status) => status switch
        {
            PropertyStatus.Pending => new() { ListingDecision.Approve, ListingDecision.Reject },
            PropertyStatus.Available => new() { ListingDecision.Suspend },
            PropertyStatus.Suspended => new() { ListingDecision.Republish, ListingDecision.Reject },
            PropertyStatus.Rejected => new() { ListingDecision.Approve },
            _ => new(),
        };

        private async Task<List<ListingChangeViewModel>> DiffAsync(ListingSnapshot old, ListingSnapshot now, CancellationToken ct)
        {
            var types = (await lookups.GetPropertyTypesAsync(ct)).ToDictionary(t => t.Id, t => t.Name);
            var areas = (await lookups.GetActiveAreasAsync(ct)).ToDictionary(a => a.Id, a => a.Name);
            string Type(int id) => types.TryGetValue(id, out var n) ? n : "—";
            string Area(int id) => areas.TryGetValue(id, out var n) ? n : "—";
            string Num(int? v) => v?.ToString(CultureInfo.InvariantCulture) ?? "—";
            string Money(decimal v) => v.ToString("N0", CultureInfo.InvariantCulture) + " جنيه";

            var rows = new List<ListingChangeViewModel>();
            void Add(string field, string a, string b)
            {
                if (!string.Equals(a, b, StringComparison.Ordinal))
                    rows.Add(new ListingChangeViewModel { Field = field, OldValue = a, NewValue = b });
            }

            Add("العنوان", old.Title, now.Title);
            Add("الوصف", old.Description ?? "—", now.Description ?? "—");
            Add("نوع المعاملة", ListingLabels.Type(old.ListingType), ListingLabels.Type(now.ListingType));
            Add("فترة الإيجار", ListingLabels.Rent(old.RentPeriod), ListingLabels.Rent(now.RentPeriod));
            Add("السعر", Money(old.Price), Money(now.Price));
            Add("المساحة", old.SizeM2.ToString("0.##", CultureInfo.InvariantCulture) + " م²", now.SizeM2.ToString("0.##", CultureInfo.InvariantCulture) + " م²");
            Add("غرف النوم", Num(old.Bedrooms), Num(now.Bedrooms));
            Add("الحمامات", Num(old.Bathrooms), Num(now.Bathrooms));
            Add("الدور", Num(old.Floor), Num(now.Floor));
            Add("التشطيب", ListingLabels.Finishing(old.FinishingType), ListingLabels.Finishing(now.FinishingType));
            Add("نوع الوحدة", Type(old.PropertyTypeId), Type(now.PropertyTypeId));
            Add("المنطقة", Area(old.AreaId), Area(now.AreaId));
            Add("عدد الصور", old.ImageCount.ToString(CultureInfo.InvariantCulture), now.ImageCount.ToString(CultureInfo.InvariantCulture));
            return rows;
        }
    }
}
