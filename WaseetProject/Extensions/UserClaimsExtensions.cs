using System.Globalization;
using System.Security.Claims;
using WaseetProject.Security;

namespace WaseetProject.Extensions
{
    // قراءة بيانات المستخدم الحالي من الكوكي:  User.GetUserId() / User.GetRole()
    public static class UserClaimsExtensions
    {
        // Id المستخدم، أو null لو مش مسجّل
        public static int? GetUserId(this ClaimsPrincipal user)
        {
            var value = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id) ? id : null;
        }

        // Id المستخدم (بس في الـ Actions اللي عليها [Authorize])
        public static int GetRequiredUserId(this ClaimsPrincipal user)
        {
            return user.GetUserId() ?? throw new InvalidOperationException("المستخدم غير مسجّل دخول.");
        }

        // اسم الدور (seeker / owner / broker / agency / agent / admin) أو null
        public static string? GetRole(this ClaimsPrincipal user) => user.FindFirst(ClaimTypes.Role)?.Value;

        public static string? GetFullName(this ClaimsPrincipal user) => user.FindFirst(ClaimTypes.Name)?.Value;

        public static string? GetEmail(this ClaimsPrincipal user) => user.FindFirst(ClaimTypes.Email)?.Value;

        public static string? GetAvatarUrl(this ClaimsPrincipal user) => user.FindFirst(WaseetClaims.AvatarUrl)?.Value;

        public static bool IsAuthenticatedUser(this ClaimsPrincipal user) => user.Identity?.IsAuthenticated == true;
    }
}
