using WaseetProject.BLL.Common;

namespace WaseetProject.Security
{
    // الصفحة اللي المستخدم بيتحول لها بعد الدخول حسب دوره
    // لو مسار لوحة اتغير نعدله هنا بس
    public static class RoleHome
    {
        private static readonly Dictionary<string, string> Paths = new(StringComparer.OrdinalIgnoreCase)
        {
            [RoleNames.Seeker] = "/Favorites",
            [RoleNames.Owner] = "/Dashboard",
            [RoleNames.Broker] = "/Dashboard",
            [RoleNames.Agency] = "/Dashboard",
            [RoleNames.Agent] = "/Dashboard",
            [RoleNames.Admin] = "/Account/Profile",
        };

        public static string PathFor(string? role)
        {
            return role is not null && Paths.TryGetValue(role, out var path) ? path : "/";
        }
    }
}
