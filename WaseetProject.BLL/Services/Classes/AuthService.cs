using Microsoft.EntityFrameworkCore;
using WaseetProject.BLL.Common;
using WaseetProject.BLL.Mapping;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.UserViewModel;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.BLL.Services.Classes
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository users;
        private readonly IRoleRepository roles;
        private readonly IPasswordHasherService hasher;

        public AuthService(IUserRepository _users, IRoleRepository _roles, IPasswordHasherService _hasher)
        {
            users = _users;
            roles = _roles;
            hasher = _hasher;
        }

        public async Task<ServiceResult<CurrentUserViewModel>> RegisterAsync(RegisterViewModel model, CancellationToken ct = default)
        {
            var roleName = model.Role?.Trim().ToLowerInvariant() ?? "";
            if (!RoleNames.SelfRegistration.Contains(roleName))
                return ServiceResult<CurrentUserViewModel>.Fail(ServiceErrorKind.Validation, "نوع الحساب غير متاح للتسجيل.");

            var email = InputNormalizer.Email(model.Email);
            if (await users.EmailExistsAsync(email, ct))
                return ServiceResult<CurrentUserViewModel>.Fail(ServiceErrorKind.Conflict, "هذا البريد الإلكتروني مسجل بالفعل. استخدم تسجيل الدخول.");

            var role = await roles.GetByNameAsync(roleName, ct);
            if (role is null)
                return ServiceResult<CurrentUserViewModel>.Fail(ServiceErrorKind.Validation, "نوع الحساب غير متاح حاليًا.");

            var user = new User
            {
                FullName = model.FullName.Trim(),
                Email = email,
                Phone = InputNormalizer.Phone(model.Phone),
                PasswordHash = hasher.Hash(model.Password),
                RoleId = role.Id,
                Role = role,
                IsActive = true,
                IsVerified = false,
                CreatedAt = DateTime.Now,
            };

            users.Add(user);
            try
            {
                await users.CompleteAsync();
            }
            catch (DbUpdateException)
            {
                // تسجيلين بنفس البريد في نفس اللحظة: الـ unique index على Users.Email هو اللي مسك التاني.
                if (await users.EmailExistsAsync(email, ct))
                    return ServiceResult<CurrentUserViewModel>.Fail(ServiceErrorKind.Conflict, "هذا البريد الإلكتروني مسجل بالفعل. استخدم تسجيل الدخول.");
                throw;
            }

            return ServiceResult<CurrentUserViewModel>.Ok(UserMapper.ToCurrent(user));
        }

        public async Task<ServiceResult<CurrentUserViewModel>> LoginAsync(LoginViewModel model, CancellationToken ct = default)
        {
            const string invalid = "البريد الإلكتروني أو كلمة المرور غير صحيحة.";

            var user = await users.GetByEmailAsync(InputNormalizer.Email(model.Email), ct);
            if (user is null || !hasher.Verify(user.PasswordHash, model.Password))
                return ServiceResult<CurrentUserViewModel>.Fail(ServiceErrorKind.Unauthorized, invalid);

            // الفحص بعد صحة كلمة المرور عشان مانكشفش وجود الحساب لحد غريب.
            if (!user.IsActive)
                return ServiceResult<CurrentUserViewModel>.Fail(ServiceErrorKind.Forbidden, "هذا الحساب موقوف إداريًا. راجع إدارة وسيط.");

            return ServiceResult<CurrentUserViewModel>.Ok(UserMapper.ToCurrent(user));
        }

        public async Task<ServiceResult> ChangePasswordAsync(int userId, ChangePasswordViewModel model, CancellationToken ct = default)
        {
            var user = await users.GetByIdAsync(userId, ct);
            if (user is null || !user.IsActive)
                return ServiceResult.Fail(ServiceErrorKind.NotFound, "الحساب غير موجود.");

            if (!hasher.Verify(user.PasswordHash, model.CurrentPassword))
                return ServiceResult.Fail(ServiceErrorKind.Validation, "كلمة المرور الحالية غير صحيحة.");

            if (model.CurrentPassword == model.NewPassword)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "كلمة المرور الجديدة يجب أن تختلف عن الحالية.");

            user.PasswordHash = hasher.Hash(model.NewPassword);
            await users.CompleteAsync();
            return ServiceResult.Ok();
        }

        public async Task<CurrentUserViewModel?> GetCurrentUserAsync(int userId, CancellationToken ct = default)
        {
            var user = await users.GetByIdWithDetailsAsync(userId, ct);
            return user is { IsActive: true } ? UserMapper.ToCurrent(user) : null;
        }
    }
}
