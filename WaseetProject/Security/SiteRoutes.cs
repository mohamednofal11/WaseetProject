using WaseetProject.BLL.Common;

namespace WaseetProject.Security
{
    public sealed record NavItem(string Key, string Label, string Icon, string Href);

    // كل روابط الهيدر والفوتر والسايدبار في مكان واحد
    // لو مسار صفحة اتغير نعدله هنا بس والـ Views متتلمسش
    public static class SiteRoutes
    {
        // عام
        public const string Home = "/";
        public const string Listings = "/Property";
        public const string Favorites = "/Favorites";
        public const string Login = "/Account/Login";
        public const string Register = "/Account/Register";
        public const string Profile = "/Account/Profile";
        public const string Privacy = "/Home/Privacy";

        // الأدمن والموظف لسه ملهمش لوحة، بيروحوا على صفحة حسابهم
        public const string AdminHome = "/Account/Profile";

        // لوحة الناشر: MVC حقيقي
        public const string Dashboard = "/Dashboard";
        public const string MyProperties = "/Owner";
        public const string MyPropertiesCreate = "/Owner/Create";

        // حساب المكتب: موظفو المكتب وبيانات المكتب
        public const string Employees = "/Employees";
        public const string Company = "/Company/Edit";

        public static string Property(int id) => $"/Property/Details/{id}";
        public static string Advertiser(int id) => $"/Advertiser/Details/{id}";

        // روابط الهيدر والفوتر العامة بالـ key
        public static string ForPublic(string key, string? role) => key switch
        {
            "home" => Home,
            "listings" => Listings,
            "sale" => Listings + "?ListingTypes=Sale",
            "rent" => Listings + "?ListingTypes=Rent",
            // اسم نوع العقار زي ما هو في الداتابيز (الـ PropertyController بيحوّله لـ Id)
            "apartments" => TypeLink("شقة"),
            "villas" => TypeLink("فيلا"),
            "land" => TypeLink("أرض"),
            "commercial" => TypeLink("محل تجاري"),
            "favorites" => Favorites,
            "auth" => Login,
            "register" => Register,
            "privacy" => Privacy,
            // أضف عقارك: الناشر على فورم دوره، الزائر على الدخول، وأي دور تاني على صفحته الرئيسية.
            "add" => PublisherForm(role) ?? (role is null ? Login : RoleHome.PathFor(role)),
            _ => Home,
        };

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

        // قايمة سايدبار الحساب حسب الدور (_AccountLayout)
        public static IReadOnlyList<NavItem> AccountMenu(string? role)
        {
            var items = new List<NavItem>();
            var profile = new NavItem("profile", "الملف الشخصي", "account-user", Profile);

            // الموظف: لوحة + العقارات المسندة له (الإضافة من جوه صفحة العقارات لو معاه صلاحية)
            if (string.Equals(role, RoleNames.Agent, StringComparison.OrdinalIgnoreCase))
            {
                items.Add(new NavItem("home", "نظرة عامة", "account-grid", Dashboard));
                items.Add(new NavItem("properties", "العقارات المسندة", "account-building", MyProperties));
                items.Add(profile);
                return items;
            }

            var publisher = role is not null && RoleNames.CanPublish.Contains(role);
            if (!publisher)
            {
                // الباحث: المفضلة هي صفحته الرئيسية
                if (string.Equals(role, RoleNames.Seeker, StringComparison.OrdinalIgnoreCase))
                    items.Add(new NavItem("favorites", "المفضلة", "public-heart", Favorites));
                items.Add(profile);
                return items;
            }

            items.Add(new NavItem("home", "نظرة عامة", "account-grid", Dashboard));
            items.Add(new NavItem("properties", "عقاراتي", "account-building", MyProperties));
            items.Add(new NavItem("add", "إضافة عقار", "account-plus", MyPropertiesCreate));

            // حساب المكتب: إدارة الموظفين وبيانات المكتب
            if (string.Equals(role, RoleNames.Agency, StringComparison.OrdinalIgnoreCase))
            {
                items.Add(new NavItem("employees", "الموظفين", "account-users", Employees));
                items.Add(new NavItem("company", "بيانات المكتب", "account-settings", Company));
            }

            items.Add(profile);
            return items;
        }

        // قايمة سايدبار الأدمن (_AdminLayout)
        public static IReadOnlyList<NavItem> AdminMenu() => new NavItem[]
        {
            new("profile", "حسابي", "account-user", Profile),
        };
    }
}
