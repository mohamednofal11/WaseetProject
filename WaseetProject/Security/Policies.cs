using WaseetProject.BLL.Common;

namespace WaseetProject.Security
{
    public static class Policies
    {
        public const string AdminOnly = "AdminOnly";

        public const string Publisher = "Publisher";

        public const string AgencyOnly = "AgencyOnly";

        public const string ListingsAccess = "ListingsAccess";

        public const string NonAdmin = "NonAdmin";

        public static void Register(Microsoft.AspNetCore.Authorization.AuthorizationOptions options)
        {
            options.AddPolicy(AdminOnly, p => p.RequireAuthenticatedUser().RequireRole(RoleNames.Admin));
            options.AddPolicy(Publisher, p => p.RequireAuthenticatedUser().RequireRole(RoleNames.CanPublish));
            options.AddPolicy(ListingsAccess, p => p.RequireAuthenticatedUser().RequireRole(RoleNames.CanManageListings));
            options.AddPolicy(AgencyOnly, p => p.RequireAuthenticatedUser().RequireRole(RoleNames.Agency));
            options.AddPolicy(NonAdmin, p => p.RequireAuthenticatedUser().RequireAssertion(ctx => !ctx.User.IsInRole(RoleNames.Admin)));
        }
    }
}
