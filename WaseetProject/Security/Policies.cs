using WaseetProject.BLL.Common;

namespace WaseetProject.Security
{
    // أسماء الـ Authorization policies
    public static class Policies
    {
        // الأدمن بس
        public const string AdminOnly = "AdminOnly";

        // اللي ينفع ينشر عقارات: مالك / سمسار / مكتب
        public const string Publisher = "Publisher";

        // حساب المكتب بس
        public const string AgencyOnly = "AgencyOnly";

        // [المكاتب والموظفين] لوحة العقارات (/Dashboard و /Owner): الناشر + موظف المكتب.
        // صلاحيات الموظف نفسها بتتفحص في OfficeAccessService مش هنا.
        public const string ListingsAccess = "ListingsAccess";

        // أي مستخدم مسجّل غير الأدمن (باحث / مالك / سمسار / مكتب / موظف)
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
