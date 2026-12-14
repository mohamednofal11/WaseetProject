using System.Security.Cryptography;
using System.Text;
using WaseetProject.BLL.Common;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.UserViewModel;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.BLL.Services.Classes
{
    public class PasswordResetService : IPasswordResetService
    {
        private static readonly TimeSpan LinkLifetime = TimeSpan.FromHours(1);
        private const int MaxPerHour = 3;

        private readonly IUserRepository users;
        private readonly IPasswordResetTokenRepository tokens;
        private readonly IPasswordHasherService hasher;
        private readonly IEmailSender email;

        public PasswordResetService(IUserRepository _users, IPasswordResetTokenRepository _tokens, IPasswordHasherService _hasher, IEmailSender _email)
        {
            users = _users;
            tokens = _tokens;
            hasher = _hasher;
            email = _email;
        }

        public async Task RequestAsync(string emailAddress, Func<string, string> buildLink, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(emailAddress))
                return;

            var user = await users.GetByEmailAsync(InputNormalizer.Email(emailAddress), ct);
            if (user is null || !user.IsActive)
                return;

            var recent = await tokens.CountSinceAsync(user.Id, DateTime.Now.AddHours(-1), ct);
            if (recent >= MaxPerHour)
                return;

            await tokens.InvalidateAllForUserAsync(user.Id, ct);

            var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
            tokens.Add(new PasswordResetToken
            {
                UserId = user.Id,
                TokenHash = Hash(token),
                ExpiresAt = DateTime.Now.Add(LinkLifetime),
                CreatedAt = DateTime.Now,
            });
            await tokens.CompleteAsync();

            var link = buildLink(token);
            var body =
                $"أهلًا {user.FullName}،\n\n" +
                "وصلنا طلب لتغيير كلمة المرور بتاعة حسابك في وسيط.\n" +
                $"افتح اللينك ده عشان تختار كلمة مرور جديدة (صالح لمدة ساعة):\n{link}\n\n" +
                "لو مش أنت اللي طلبت، تجاهل الرسالة دي وكلمة مرورك هتفضل زي ما هي.";

            await email.SendAsync(user.Email, "تغيير كلمة المرور - وسيط", body, ct);
        }

        public async Task<bool> IsValidTokenAsync(string token, CancellationToken ct = default)
        {
            return await FindUsableAsync(token, ct) is not null;
        }

        public async Task<ServiceResult> ResetAsync(ResetPasswordViewModel model, CancellationToken ct = default)
        {
            var record = await FindUsableAsync(model.Token, ct);
            if (record is null)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "اللينك غير صالح أو انتهت صلاحيته. اطلب لينك جديد.");

            record.User.PasswordHash = hasher.Hash(model.NewPassword);
            record.UsedAt = DateTime.Now;
            await tokens.CompleteAsync();

            await tokens.InvalidateAllForUserAsync(record.UserId, ct);
            return ServiceResult.Ok();
        }

        private async Task<PasswordResetToken?> FindUsableAsync(string? token, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(token) || token.Length != 64)
                return null;

            var record = await tokens.GetByHashAsync(Hash(token), ct);
            if (record is null || record.UsedAt is not null || record.ExpiresAt <= DateTime.Now || !record.User.IsActive)
                return null;

            return record;
        }

        private static string Hash(string token)
        {
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token))).ToLowerInvariant();
        }
    }
}
