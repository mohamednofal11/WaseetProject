using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Common;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.UserViewModel;
using WaseetProject.Extensions;
using WaseetProject.Models;
using WaseetProject.Security;
using WaseetProject.Storage;

namespace WaseetProject.Controllers
{
    // الدخول / التسجيل / الخروج / الحساب
    public class AccountController : BaseController
    {
        private readonly IAuthService auth;
        private readonly IUserService users;
        private readonly ILoginAttemptTracker attempts;
        private readonly IAvatarStorage avatars;

        public AccountController(IAuthService _auth, IUserService _users, ILoginAttemptTracker _attempts, IAvatarStorage _avatars)
        {
            auth = _auth;
            users = _users;
            attempts = _attempts;
            avatars = _avatars;
        }

        // الدخول

        [HttpGet, AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.IsAuthenticatedUser()) return RedirectToLocal(returnUrl);
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost, AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            if (attempts.GetLockout(model.Email, ip) is { } wait)
            {
                var minutes = Math.Max(1, (int)Math.Ceiling(wait.TotalMinutes));
                Response.StatusCode = StatusCodes.Status429TooManyRequests;
                ModelState.AddModelError(string.Empty, $"محاولات دخول خاطئة كتير. حاول تاني بعد {minutes} دقيقة.");
                return View(model);
            }

            var result = await auth.LoginAsync(model, ct);
            if (!result.Succeeded)
            {
                // بنعدّ بس محاولات كلمة المرور/البريد الغلط (مش الحساب الموقوف).
                if (result.Kind == ServiceErrorKind.Unauthorized)
                    attempts.RegisterFailure(model.Email, ip);

                ModelState.AddServiceError(result);
                return View(model);
            }

            attempts.RegisterSuccess(model.Email, ip);
            await SignInAsync(result.Value!, model.RememberMe);
            return RedirectToLocal(model.ReturnUrl, result.Value!.RoleName);
        }

        // التسجيل

        [HttpGet, AllowAnonymous]
        public IActionResult Register(string? role = null)
        {
            if (User.IsAuthenticatedUser()) return RedirectToLocal(null);

            var selected = RoleNames.Seeker;
            var requested = role?.Trim().ToLowerInvariant();
            if (requested is not null && RoleNames.SelfRegistration.Contains(requested))
                selected = requested;

            return View(new RegisterViewModel { Role = selected });
        }

        [HttpPost, AllowAnonymous]
        public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await auth.RegisterAsync(model, ct);
            if (!result.Succeeded)
            {
                // البريد المكرر يظهر تحت حقل البريد، وباقي الأخطاء في الأعلى.
                ModelState.AddServiceError(result, result.Kind == ServiceErrorKind.Conflict ? nameof(RegisterViewModel.Email) : "");
                return View(model);
            }

            await SignInAsync(result.Value!, persistent: false);
            TempData["Success"] = "تم إنشاء حسابك بنجاح. أهلًا بيك في وسيط.";
            return RedirectToLocal(null, result.Value!.RoleName);
        }

        // الخروج

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return LocalRedirect("~/");
        }

        [HttpGet, AllowAnonymous]
        public IActionResult AccessDenied()
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return View();
        }

        // الحساب

        [HttpGet, Authorize]
        public async Task<IActionResult> Profile(CancellationToken ct)
        {
            var page = await BuildProfilePageAsync(null, ct);
            return page is null ? NotFound() : View(page);
        }

        [HttpPost, Authorize, RequestSizeLimit(3 * 1024 * 1024)]
        public async Task<IActionResult> Profile(
            [Bind(Prefix = "Form")] EditProfileViewModel form,
            IFormFile? avatar,
            bool removeAvatar,
            CancellationToken ct)
        {
            var current = await users.GetProfileAsync(CurrentUserId, ct);
            if (!current.Succeeded) return FailureResult(current);
            var oldAvatar = current.Value!.AvatarUrl;

            // رابط الصورة مبيجيش من الفورم أبداً (ده كان بيسمح بحط أي رابط خارجي): الصورة إما الحالية، أو اللي اترفعت، أو اتمسحت.
            ModelState.Remove("Form.AvatarUrl");
            form.AvatarUrl = oldAvatar;

            string? uploadedUrl = null;
            if (avatar is { Length: > 0 })
            {
                var (url, error) = await avatars.SaveAsync(avatar, CurrentUserId, ct);
                if (error is not null) ModelState.AddModelError("avatar", error);
                else uploadedUrl = url;
            }

            if (!ModelState.IsValid)
            {
                avatars.DeleteIfOurs(uploadedUrl);
                var invalidPage = await BuildProfilePageAsync(form, ct);
                return invalidPage is null ? NotFound() : View(invalidPage);
            }

            if (uploadedUrl is not null) form.AvatarUrl = uploadedUrl;
            else if (removeAvatar) form.AvatarUrl = null;

            var result = await users.UpdateProfileAsync(CurrentUserId, form, ct);
            if (!result.Succeeded)
            {
                avatars.DeleteIfOurs(uploadedUrl);
                if (result.Kind != ServiceErrorKind.Validation) return FailureResult(result);

                ModelState.AddServiceError(result);
                form.AvatarUrl = oldAvatar;
                var failedPage = await BuildProfilePageAsync(form, ct);
                return failedPage is null ? NotFound() : View(failedPage);
            }

            if (form.AvatarUrl != oldAvatar) avatars.DeleteIfOurs(oldAvatar);

            await RefreshSignInAsync(ct);
            TempData["Success"] = "تم حفظ بياناتك.";
            return RedirectToAction(nameof(Profile));
        }

        [HttpGet, Authorize]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        [HttpPost, Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await auth.ChangePasswordAsync(CurrentUserId, model, ct);
            if (!result.Succeeded)
            {
                if (result.Kind == ServiceErrorKind.NotFound) return FailureResult(result);

                ModelState.AddServiceError(result);
                return View(model);
            }

            TempData["Success"] = "تم تغيير كلمة المرور.";
            return RedirectToAction(nameof(Profile));
        }

        // الملف المهني (واتساب + نبذة) للسمسار وحساب المكتب
        [HttpGet, Authorize(Roles = "broker,agency")]
        public async Task<IActionResult> BrokerProfile(CancellationToken ct)
        {
            var profile = await users.GetProfileAsync(CurrentUserId, ct);
            if (!profile.Succeeded) return FailureResult(profile);

            var broker = profile.Value!.BrokerProfile;
            return View(new EditBrokerProfileViewModel
            {
                Whatsapp = broker?.Whatsapp,
                Bio = broker?.Bio,
            });
        }

        [HttpPost, Authorize(Roles = "broker,agency")]
        public async Task<IActionResult> BrokerProfile(EditBrokerProfileViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await users.UpdateBrokerProfileAsync(CurrentUserId, model, ct);
            if (!result.Succeeded)
            {
                if (result.Kind != ServiceErrorKind.Validation) return FailureResult(result);

                ModelState.AddServiceError(result);
                return View(model);
            }

            TempData["Success"] = "تم حفظ الملف المهني.";
            return RedirectToAction(nameof(Profile));
        }

        // helpers

        private async Task<ProfilePageViewModel?> BuildProfilePageAsync(EditProfileViewModel? form, CancellationToken ct)
        {
            var result = await users.GetProfileAsync(CurrentUserId, ct);
            if (!result.Succeeded) return null;

            var profile = result.Value!;
            return new ProfilePageViewModel
            {
                Profile = profile,
                Form = form ?? new EditProfileViewModel
                {
                    FullName = profile.FullName,
                    Phone = profile.Phone ?? "",
                    AvatarUrl = profile.AvatarUrl,
                },
            };
        }

        private Task SignInAsync(CurrentUserViewModel user, bool persistent, AuthenticationProperties? existing = null)
        {
            var properties = existing ?? new AuthenticationProperties
            {
                IsPersistent = persistent,
                AllowRefresh = true,
                ExpiresUtc = persistent ? DateTimeOffset.UtcNow.AddDays(14) : null,
            };

            return HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                WaseetClaims.CreatePrincipal(user),
                properties);
        }

        // بعد تعديل الاسم/الصورة: نعيد بناء الكوكي بالبيانات الجديدة ونحافظ على مدة الجلسة
        private async Task RefreshSignInAsync(CancellationToken ct)
        {
            var current = await auth.GetCurrentUserAsync(CurrentUserId, ct);
            if (current is null)
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return;
            }

            var existing = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            await SignInAsync(current, existing.Properties?.IsPersistent ?? false, existing.Properties);
        }

        // تحويل آمن: returnUrl لازم يكون محلي (يمنع open redirect)، وإلا نروح لصفحة الدور
        private IActionResult RedirectToLocal(string? returnUrl, string? role = null)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return LocalRedirect(RoleHome.PathFor(role ?? User.GetRole()));
        }
    }
}
