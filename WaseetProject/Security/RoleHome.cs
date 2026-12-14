using WaseetProject.BLL.Common;

namespace WaseetProject.Security
{
    public static class RoleHome
    {
        private static readonly Dictionary<string, string> Paths = new(StringComparer.OrdinalIgnoreCase)
        {
            [RoleNames.Seeker] = "/Favorites",
            [RoleNames.Owner] = "/Dashboard",
            [RoleNames.Broker] = "/Dashboard",
            [RoleNames.Agency] = "/Dashboard",
            [RoleNames.Agent] = "/Dashboard",
            [RoleNames.Admin] = "/Admin",
        };

        public static string PathFor(string? role)
        {
            return role is not null && Paths.TryGetValue(role, out var path) ? path : "/";
        }
    }
}
