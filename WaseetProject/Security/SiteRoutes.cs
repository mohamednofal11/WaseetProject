using WaseetProject.BLL.Common;

namespace WaseetProject.Security
{
    public sealed record NavItem(string Key, string Label, string Icon, string Href, int Badge = 0);

    public static class SiteRoutes
    {
        public const string Home = "/";
        public const string Listings = "/Property";
        public const string Favorites = "/Favorites";
        public const string Login = "/Account/Login";
        public const string Register = "/Account/Register";
        public const string Profile = "/Account/Profile";
        public const string Privacy = "/Home/Privacy";
        public const string Contact = "/Contact";
        public const string MyPayments = "/Payments/Mine";
        public const string Support = "/Support";
        public static string SupportFor(int id) => $"/Support/{id}";

        public const string AdminHome = "/Admin";
        public const string Chat = "/Chat";
        public const string Purchases = "/Purchases";
        public static string ChatFor(int id) => $"/Chat/{id}";
        public static string ChatStart(int propertyId) => $"/Chat/Start/{propertyId}";
        public static string Checkout(int propertyId) => $"/Checkout/{propertyId}";
        public static string Receipt(string reference) => $"/Checkout/Receipt/{Uri.EscapeDataString(reference)}";

        public const string Dashboard = "/Dashboard";
        public const string MyProperties = "/Owner";
        public const string MyPropertiesCreate = "/Owner/Create";

        public const string Employees = "/Employees";
        public const string Company = "/Company/Edit";

        public static string Property(int id) => $"/Property/Details/{id}";
        public static string Advertiser(int id) => $"/Advertiser/Details/{id}";

        public static string ForPublic(string key, string? role) => key switch
        {
            "home" => Home,
            "listings" => Listings,
            "sale" => Listings + "?ListingTypes=Sale",
            "rent" => Listings + "?ListingTypes=Rent",
            "apartments" => TypeLink("شقة"),
            "villas" => TypeLink("فيلا"),
            "land" => TypeLink("أرض"),
            "commercial" => TypeLink("محل تجاري"),
            "favorites" => Favorites,
            "auth" => Login,
            "register" => Register,
            "privacy" => Privacy,
            "contact" => Contact,
            "add" => PublisherForm(role) ?? (role is null ? Login : RoleHome.PathFor(role)),
            _ => Home,
        };

        public static bool ShowAddProperty(string? role) => role is null || RoleNames.CanManageListings.Contains(role);

        private static string TypeLink(string typeName) => Listings + "?type=" + Uri.EscapeDataString(typeName);

        public static string? PublisherForm(string? role)
        {
            return role is not null && RoleNames.CanPublish.Contains(role) ? MyPropertiesCreate : null;
        }

        public static string RoleLabel(string? role) => role?.ToLowerInvariant() switch
        {
            RoleNames.Seeker => "باحث عن عقار",
            RoleNames.Owner => "حساب مالك",
            RoleNames.Broker => "حساب سمسار",
            RoleNames.Agency => "حساب مكتب",
            RoleNames.Agent => "حساب موظف",
            RoleNames.Admin => "مدير النظام",
            _ => "حساب",
        };

        public static IReadOnlyList<NavItem> AccountMenu(string? role)
        {
            var items = new List<NavItem>();
            var profile = new NavItem("profile", "الملف الشخصي", "account-user", Profile);

            if (string.Equals(role, RoleNames.Agent, StringComparison.OrdinalIgnoreCase))
            {
                items.Add(new NavItem("home", "نظرة عامة", "account-grid", Dashboard));
                items.Add(new NavItem("properties", "العقارات المسندة", "account-building", MyProperties));
                items.Add(new NavItem("chat", "المحادثات", "account-mail", Chat));
                items.Add(new NavItem("purchases", "مشترياتي", "account-file", Purchases));
                items.Add(new NavItem("payments", "مدفوعاتي", "account-file", MyPayments));
                items.Add(profile);
                return items;
            }

            var publisher = role is not null && RoleNames.CanPublish.Contains(role);
            if (!publisher)
            {
                if (string.Equals(role, RoleNames.Seeker, StringComparison.OrdinalIgnoreCase))
                {
                    items.Add(new NavItem("favorites", "المفضلة", "public-heart", Favorites));
                    items.Add(new NavItem("chat", "المحادثات", "account-mail", Chat));
                    items.Add(new NavItem("purchases", "مشترياتي", "account-file", Purchases));
                }
                items.Add(profile);
                return items;
            }

            items.Add(new NavItem("home", "نظرة عامة", "account-grid", Dashboard));
            items.Add(new NavItem("properties", "عقاراتي", "account-building", MyProperties));
            items.Add(new NavItem("add", "إضافة عقار", "account-plus", MyPropertiesCreate));
            items.Add(new NavItem("inquiries", "الرسائل", "account-mail", "/Inquiries"));
            items.Add(new NavItem("chat", "المحادثات", "account-mail", Chat));
            items.Add(new NavItem("purchases", "مشترياتي", "account-file", Purchases));
            items.Add(new NavItem("payments", "مدفوعاتي", "account-file", MyPayments));

            if (string.Equals(role, RoleNames.Agency, StringComparison.OrdinalIgnoreCase))
            {
                items.Add(new NavItem("employees", "الموظفين", "account-users", Employees));
                items.Add(new NavItem("company", "بيانات المكتب", "account-settings", Company));
            }

            items.Add(profile);
            return items;
        }

     
        public static IReadOnlyList<NavItem> AdminMenu() => AdminMenu(null);

        public static IReadOnlyList<NavItem> AdminMenu(WaseetProject.BLL.ViewModels.AdminViewModel.AdminSidebarCounts? counts) => new NavItem[]
        {
            new("home", "الرئيسية", "admin-home", AdminHome),
            new("review", "مراجعة الإعلانات", "admin-building", "/reviewprop/propview", counts?.PendingListings ?? 0),
            new("edits", "مراجعة التعديلات", "admin-edit", "/Admin/Edits", counts?.PendingEdits ?? 0),
            new("listings", "كل العقارات", "account-building", "/Admin/Listings"),
            new("users", "المستخدمون", "admin-users", "/Admin/Users"),
            new("companies", "المكاتب العقارية", "admin-building", "/Admin/Companies", counts?.PendingCompanies ?? 0),
            new("verifications", "طلبات التوثيق", "admin-shield", "/Admin/Verifications", counts?.VerificationRequests ?? 0),
            new("reports", "البلاغات", "admin-flag", "/Admin/Reports", counts?.OpenReports ?? 0),
            new("payments", "المدفوعات", "admin-file", "/Admin/Payments"),
            new("contact", "رسائل التواصل", "admin-bell", "/Admin/ContactMessages", counts?.NewContactMessages ?? 0),
            new("notifications", "الإشعارات", "admin-bell", "/Notifications", counts?.UnreadNotifications ?? 0),
            new("profile", "حسابي", "account-user", Profile),
        };
    }
}
