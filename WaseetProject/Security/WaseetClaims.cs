using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using WaseetProject.BLL.ViewModels.UserViewModel;

namespace WaseetProject.Security
{
    // بناء الـ Claims اللي بتتخزن في كوكي الدخول (مفيش PasswordHash ولا أي حاجة سرّية)
    public static class WaseetClaims
    {
        public const string AvatarUrl = "waseet:avatar_url";
        public const string IsVerified = "waseet:is_verified";

        public static ClaimsPrincipal CreatePrincipal(CurrentUserViewModel user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString(CultureInfo.InvariantCulture)),
                new(ClaimTypes.Name, user.FullName),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, user.RoleName),
                new(IsVerified, user.IsVerified ? "true" : "false"),
            };

            if (!string.IsNullOrWhiteSpace(user.AvatarUrl))
                claims.Add(new Claim(AvatarUrl, user.AvatarUrl));

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme,
                ClaimTypes.Name,
                ClaimTypes.Role);

            return new ClaimsPrincipal(identity);
        }
    }
}
