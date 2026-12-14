using System.Security.Cryptography;
using System.Text;
using WaseetProject.BLL.Common;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.UserViewModel;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.BLL.Services.Classes
{
    public class PhoneVerificationService : IPhoneVerificationService
    {
        private static readonly TimeSpan CodeLifetime = TimeSpan.FromMinutes(10);
        private static readonly TimeSpan ResendCooldown = TimeSpan.FromMinutes(1);
        private const int MaxPerHour = 5;
        private const int MaxAttempts = 5;

        private readonly IUserRepository users;
        private readonly IPhoneVerificationCodeRepository codes;
        private readonly IOtpSender sender;

        public PhoneVerificationService(IUserRepository _users, IPhoneVerificationCodeRepository _codes, IOtpSender _sender)
        {
            users = _users;
            codes = _codes;
            sender = _sender;
        }

        public async Task<VerifyPhoneViewModel?> GetStatusAsync(int userId, CancellationToken ct = default)
        {
            var user = await users.GetByIdAsync(userId, ct);
            if (user is null || !user.IsActive)
                return null;

            return new VerifyPhoneViewModel
            {
                Phone = Mask(user.Phone),
                IsVerified = user.PhoneVerifiedAt is not null,
                ResendAfterSeconds = await SecondsUntilResendAsync(userId, ct),
            };
        }

        public async Task<ServiceResult> SendCodeAsync(int userId, CancellationToken ct = default)
        {
            var user = await users.GetByIdAsync(userId, ct);
            if (user is null || !user.IsActive)
                return ServiceResult.Fail(ServiceErrorKind.NotFound, "الحساب غير موجود.");

            if (string.IsNullOrWhiteSpace(user.Phone))
                return ServiceResult.Fail(ServiceErrorKind.Validation, "ضيف رقم موبايلك من الملف الشخصي الأول.");

            if (user.PhoneVerifiedAt is not null)
                return ServiceResult.Fail(ServiceErrorKind.Conflict, "رقم موبايلك متأكد بالفعل.");

            var wait = await SecondsUntilResendAsync(userId, ct);
            if (wait > 0)
                return ServiceResult.Fail(ServiceErrorKind.Validation, $"استنى {wait} ثانية قبل ما تطلب كود جديد.");

            if (await codes.CountSinceAsync(userId, DateTime.Now.AddHours(-1), ct) >= MaxPerHour)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "طلبت أكواد كتير. جرّب تاني بعد ساعة.");

            await codes.InvalidateAllForUserAsync(userId, ct);

            var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            codes.Add(new PhoneVerificationCode
            {
                UserId = userId,
                Phone = user.Phone,
                CodeHash = Hash(userId, user.Phone, code),
                Attempts = 0,
                ExpiresAt = DateTime.Now.Add(CodeLifetime),
                CreatedAt = DateTime.Now,
            });
            await codes.CompleteAsync();

            await sender.SendAsync(user.Phone, code, ct);
            return ServiceResult.Ok();
        }

        public async Task<ServiceResult> VerifyAsync(int userId, string code, CancellationToken ct = default)
        {
            var record = await codes.GetLatestUnusedAsync(userId, ct);
            if (record is null || record.ExpiresAt <= DateTime.Now)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "الكود انتهت صلاحيته. اطلب كود جديد.");

            var user = record.User;
            if (!user.IsActive)
                return ServiceResult.Fail(ServiceErrorKind.NotFound, "الحساب غير موجود.");

            if (user.PhoneVerifiedAt is not null)
                return ServiceResult.Ok();

            if (record.Phone != user.Phone)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "رقم الموبايل اتغير. اطلب كود جديد.");

            if (record.Attempts >= MaxAttempts)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "محاولات غلط كتير. اطلب كود جديد.");

            var expected = Convert.FromHexString(record.CodeHash);
            var actual = Convert.FromHexString(Hash(userId, user.Phone!, code?.Trim() ?? string.Empty));
            if (!CryptographicOperations.FixedTimeEquals(expected, actual))
            {
                record.Attempts++;
                await codes.CompleteAsync();

                var left = MaxAttempts - record.Attempts;
                return ServiceResult.Fail(ServiceErrorKind.Validation,
                    left > 0 ? $"الكود غلط. فاضلك {left} محاولات." : "محاولات غلط كتير. اطلب كود جديد.");
            }

            record.UsedAt = DateTime.Now;
            user.PhoneVerifiedAt = DateTime.Now;
            await codes.CompleteAsync();

            await codes.InvalidateAllForUserAsync(userId, ct);
            return ServiceResult.Ok();
        }

        private async Task<int> SecondsUntilResendAsync(int userId, CancellationToken ct)
        {
            var last = await codes.GetLastSentAtAsync(userId, ct);
            if (last is null) return 0;

            var remaining = last.Value.Add(ResendCooldown) - DateTime.Now;
            return remaining > TimeSpan.Zero ? (int)Math.Ceiling(remaining.TotalSeconds) : 0;
        }

        private static string Hash(int userId, string phone, string code)
        {
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{userId}:{phone}:{code}"))).ToLowerInvariant();
        }

        private static string? Mask(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone) || phone.Length < 7) return phone;
            return phone[..3] + new string('•', phone.Length - 6) + phone[^3..];
        }
    }
}