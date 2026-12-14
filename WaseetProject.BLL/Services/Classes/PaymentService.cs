using System.Globalization;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using WaseetProject.BLL.Common;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.PaymentViewModel;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.BLL.Services.Classes
{
    public class PaymentService : IPaymentService
    {
        public const string DeclinedCard = "4000000000000002";

        private const int AdminListLimit = 500;
        private const string ReferenceAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        private const string AlreadySold = "العقار ده اتشرى بالفعل عن طريق وسيط ومبقاش متاح للشراء.";

        private readonly IPaymentRepository payments;
        private readonly IPropertyRepository properties;
        private readonly IUserRepository users;
        private readonly INotificationService notifications;

        public PaymentService(IPaymentRepository _payments, IPropertyRepository _properties, IUserRepository _users,
            INotificationService _notifications)
        {
            payments = _payments;
            properties = _properties;
            users = _users;
            notifications = _notifications;
        }

        public async Task<ServiceResult<CheckoutSummaryViewModel>> GetCheckoutAsync(int buyerId, int propertyId, CancellationToken ct = default)
        {
            var check = await CheckPurchasableAsync(buyerId, propertyId, ct);
            if (!check.Succeeded) return ServiceResult<CheckoutSummaryViewModel>.Fail(check.Kind, check.Error!);

            var p = check.Value!;
            return ServiceResult<CheckoutSummaryViewModel>.Ok(new CheckoutSummaryViewModel
            {
                PropertyId = p.Id,
                Title = p.Title,
                AreaName = p.Area?.Name ?? "",
                PropertyTypeName = p.PropertyType?.Name ?? "",
                SizeM2 = p.SizeM2,
                Price = p.Price,
                ImageUrl = p.propertyImages.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).Select(i => i.Url).FirstOrDefault(),
            });
        }

        public async Task<ServiceResult<string>> PayAsync(int buyerId, int propertyId, CheckoutFormViewModel form, CancellationToken ct = default)
        {
            var digits = new string((form.CardNumber ?? "").Where(c => !char.IsWhiteSpace(c) && c != '-').ToArray());
            if (digits.Length is < 12 or > 19 || !digits.All(char.IsAsciiDigit) || !PassesLuhn(digits))
                return ServiceResult<string>.Fail(ServiceErrorKind.Validation, "رقم البطاقة غير صحيح.");
            if (!TryParseExpiry(form.Expiry, out var expiryEnd))
                return ServiceResult<string>.Fail(ServiceErrorKind.Validation, "اكتب تاريخ الانتهاء بالشكل MM/YY.");
            if (expiryEnd < DateTime.Today)
                return ServiceResult<string>.Fail(ServiceErrorKind.Validation, "البطاقة منتهية الصلاحية.");
            var cvv = form.Cvv?.Trim() ?? "";
            if (cvv.Length is < 3 or > 4 || !cvv.All(char.IsAsciiDigit))
                return ServiceResult<string>.Fail(ServiceErrorKind.Validation, "رمز CVV غير صحيح.");
            if (string.IsNullOrWhiteSpace(form.CardName))
                return ServiceResult<string>.Fail(ServiceErrorKind.Validation, "اكتب الاسم كما هو على البطاقة.");

            var check = await CheckPurchasableAsync(buyerId, propertyId, ct);
            if (!check.Succeeded) return ServiceResult<string>.Fail(check.Kind, check.Error!);
            var property = check.Value!;

            var payment = new Payment
            {
                PropertyId = property.Id,
                BuyerId = buyerId,
                Amount = property.Price,
                Reference = await NewReferenceAsync(ct),
                CreatedAt = DateTime.Now,
                CardLast4 = digits[^4..],
            };

            if (digits == DeclinedCard)
            {
                payment.Status = PaymentStatus.Failed;
                payments.Add(payment);
                await payments.CompleteAsync();
                return ServiceResult<string>.Fail(ServiceErrorKind.Validation, "تم رفض البطاقة. جرّب بطاقة تانية.");
            }

            payment.Status = PaymentStatus.Paid;
            payment.PaidAt = DateTime.Now;
            payment.CommissionAmount = CommissionRates.CommissionOf(payment.Amount);
            payment.NetToAdvertiser = payment.Amount - payment.CommissionAmount;
            payments.Add(payment);

            var tracked = await properties.GetById(property.Id, ct);
            if (tracked is null || tracked.Status != PropertyStatus.Available)
                return ServiceResult<string>.Fail(ServiceErrorKind.Conflict, AlreadySold);
            tracked.Status = PropertyStatus.Reserved;
            tracked.IsFeatured = false;

            try
            {
                await payments.CompleteAsync();
            }
            catch (DbUpdateException)
            {
                return ServiceResult<string>.Fail(ServiceErrorKind.Conflict, AlreadySold);
            }

            var amount = payment.Amount.ToString("N0", CultureInfo.InvariantCulture);
            var net = payment.NetToAdvertiser.ToString("#,0.##", CultureInfo.InvariantCulture);
            await notifications.CreateAsync(property.UserId, NotificationTypes.PropertyPurchased,
                "تم بيع عقارك عبر وسيط", $"تم بيع عقارك «{property.Title}». صافي المبلغ: {net} جنيه. رقم العملية: {payment.Reference}", "/Payments/Mine", ct);
            await notifications.NotifyAdminsAsync(NotificationTypes.PropertyPurchased,
                "عملية شراء جديدة", $"«{property.Title}» بمبلغ {amount} جنيه. رقم العملية: {payment.Reference}", "/Admin/Payments", ct);
            await notifications.CreateAsync(buyerId, NotificationTypes.PropertyPurchased,
                "تم الدفع بنجاح", $"اشتريت «{property.Title}». رقم العملية: {payment.Reference}", $"/Checkout/Receipt/{payment.Reference}", ct);

            return ServiceResult<string>.Ok(payment.Reference);
        }

        public async Task<ServiceResult<ReceiptViewModel>> GetReceiptAsync(int userId, string reference, bool isAdmin, CancellationToken ct = default)
        {
            var payment = string.IsNullOrWhiteSpace(reference) ? null : await payments.GetByReferenceAsync(reference.Trim(), ct);
            if (payment is null || (!isAdmin && payment.BuyerId != userId))
                return ServiceResult<ReceiptViewModel>.Fail(ServiceErrorKind.NotFound, "الإيصال غير موجود.");

            return ServiceResult<ReceiptViewModel>.Ok(new ReceiptViewModel
            {
                Reference = payment.Reference,
                PropertyId = payment.PropertyId,
                PropertyTitle = payment.Property.Title,
                AreaName = payment.Property.Area?.Name ?? "",
                Amount = payment.Amount,
                Status = payment.Status,
                CreatedAt = payment.CreatedAt,
                PaidAt = payment.PaidAt,
                CardLast4 = payment.CardLast4,
            });
        }

        public async Task<List<PaymentItemViewModel>> GetMyPurchasesAsync(int buyerId, CancellationToken ct = default)
        {
            var items = await payments.GetByBuyerAsync(buyerId, ct);
            return items.Select(p => ToItem(p, null)).ToList();
        }

        public async Task<AdminPaymentsViewModel> GetAllAsync(CancellationToken ct = default)
        {
            var items = await payments.GetAllAsync(AdminListLimit, ct);
            return new AdminPaymentsViewModel
            {
                Items = items.Select(ToAdminItem).ToList(),
                PaidCount = items.Count(p => p.Status == PaymentStatus.Paid),
                PaidTotal = items.Where(p => p.Status == PaymentStatus.Paid).Sum(p => p.Amount),
                TotalCommission = items.Where(p => p.Status == PaymentStatus.Paid).Sum(CommissionOf),
                RefundedCount = items.Count(p => p.Status == PaymentStatus.Refunded),
                FailedCount = items.Count(p => p.Status == PaymentStatus.Failed),
            };
        }

        public async Task<SellerPaymentsViewModel> GetMySalesAsync(int sellerId, CancellationToken ct = default)
        {
            var items = (await payments.GetPaidForSellerAsync(sellerId, ct)).Select(p => new SellerPaymentItemViewModel
            {
                PropertyId = p.PropertyId,
                PropertyTitle = p.Property?.Title ?? "",
                Reference = p.Reference,
                PaidAt = p.PaidAt ?? p.CreatedAt,
                NetAmount = p.Amount - CommissionOf(p),
            }).ToList();
            return new SellerPaymentsViewModel
            {
                Items = items,
                SalesCount = items.Count,
                TotalNet = items.Sum(i => i.NetAmount),
            };
        }

        public async Task<ServiceResult> RefundAsync(int adminId, int paymentId, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync(users, adminId, ct);
            if (denied is not null) return denied;

            var payment = await payments.GetByIdAsync(paymentId, ct);
            if (payment is null)
                return ServiceResult.Fail(ServiceErrorKind.NotFound, "العملية غير موجودة.");
            if (payment.Status != PaymentStatus.Paid)
                return ServiceResult.Fail(ServiceErrorKind.Conflict, "العملية دي مش مدفوعة عشان تسترد.");

            payment.Status = PaymentStatus.Refunded;
            if (payment.Property.Status == PropertyStatus.Reserved)
                payment.Property.Status = PropertyStatus.Available;
            await payments.CompleteAsync();

            var amount = payment.Amount.ToString("N0", CultureInfo.InvariantCulture);
            await notifications.CreateAsync(payment.BuyerId, NotificationTypes.PaymentRefunded,
                "تم استرداد المبلغ", $"تم استرداد {amount} جنيه لعملية {payment.Reference} («{payment.Property.Title}»).", "/Purchases", ct);
            await notifications.CreateAsync(payment.Property.UserId, NotificationTypes.PaymentRefunded,
                "تم إلغاء عملية شراء", $"عملية شراء «{payment.Property.Title}» اتلغت، والإعلان رجع متاح تاني.", "/Owner", ct);

            return ServiceResult.Ok();
        }

        private async Task<ServiceResult<Property>> CheckPurchasableAsync(int buyerId, int propertyId, CancellationToken ct)
        {
            if (await payments.HasPaidAsync(propertyId, ct))
                return ServiceResult<Property>.Fail(ServiceErrorKind.Conflict, AlreadySold);

            var property = await properties.GetDetailsAsync(propertyId, ct);
            if (property is null || !await properties.IsPublicAsync(propertyId, ct))
                return ServiceResult<Property>.Fail(ServiceErrorKind.NotFound, "العقار غير موجود أو غير متاح للشراء حاليًا.");
            if (property.ListingType != ListingType.Sale)
                return ServiceResult<Property>.Fail(ServiceErrorKind.Validation, "الشراء عبر وسيط متاح لعقارات البيع بس.");
            if (property.UserId == buyerId)
                return ServiceResult<Property>.Fail(ServiceErrorKind.Validation, "مينفعش تشتري إعلانك.");
            if (property.Price <= 0)
                return ServiceResult<Property>.Fail(ServiceErrorKind.Validation, "سعر العقار غير محدد.");

            return ServiceResult<Property>.Ok(property);
        }

        private async Task<string> NewReferenceAsync(CancellationToken ct)
        {
            while (true)
            {
                var chars = new char[8];
                for (var i = 0; i < chars.Length; i++)
                    chars[i] = ReferenceAlphabet[RandomNumberGenerator.GetInt32(ReferenceAlphabet.Length)];
                var reference = "WST-" + new string(chars);
                if (!await payments.ReferenceExistsAsync(reference, ct)) return reference;
            }
        }

        private static bool PassesLuhn(string digits)
        {
            var sum = 0;
            var doubleIt = false;
            for (var i = digits.Length - 1; i >= 0; i--)
            {
                var d = digits[i] - '0';
                if (doubleIt)
                {
                    d *= 2;
                    if (d > 9) d -= 9;
                }
                sum += d;
                doubleIt = !doubleIt;
            }
            return sum % 10 == 0;
        }

        private static bool TryParseExpiry(string? value, out DateTime endOfMonth)
        {
            endOfMonth = default;
            var parts = (value ?? "").Trim().Split('/', '-');
            if (parts.Length != 2) return false;
            if (!int.TryParse(parts[0].Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var month) || month is < 1 or > 12) return false;
            if (!int.TryParse(parts[1].Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var year)) return false;
            if (year < 100) year += 2000;
            if (year is < 2000 or > 2100) return false;
            endOfMonth = new DateTime(year, month, 1).AddMonths(1).AddDays(-1);
            return true;
        }

        private static PaymentItemViewModel ToItem(Payment p, string? buyerName) => new()
        {
            Id = p.Id,
            Reference = p.Reference,
            PropertyId = p.PropertyId,
            PropertyTitle = p.Property?.Title ?? "",
            BuyerName = buyerName,
            Amount = p.Amount,
            Status = p.Status,
            CreatedAt = p.CreatedAt,
            PaidAt = p.PaidAt,
            CardLast4 = p.CardLast4,
        };

        private static AdminPaymentItemViewModel ToAdminItem(Payment p) => new()
        {
            Id = p.Id,
            Reference = p.Reference,
            PropertyId = p.PropertyId,
            PropertyTitle = p.Property?.Title ?? "",
            BuyerName = p.Buyer?.FullName,
            Amount = p.Amount,
            Status = p.Status,
            CreatedAt = p.CreatedAt,
            PaidAt = p.PaidAt,
            CardLast4 = p.CardLast4,
            CommissionAmount = CommissionOf(p),
            NetToAdvertiser = p.Status == PaymentStatus.Paid ? p.Amount - CommissionOf(p) : 0m,
        };

        private static decimal CommissionOf(Payment p) => p.Status != PaymentStatus.Paid ? 0m : p.CommissionAmount > 0 || p.Amount <= 0 ? p.CommissionAmount : CommissionRates.CommissionOf(p.Amount);
    }
}
