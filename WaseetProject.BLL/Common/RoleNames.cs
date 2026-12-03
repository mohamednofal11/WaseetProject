namespace WaseetProject.BLL.Common
{
    // أسماء الأدوار زي ما هي متخزنة في جدول roles (الـ Seeder بيخزّن الـ slug)
    public static class RoleNames
    {
        public const string Seeker = "seeker";
        public const string Owner = "owner";
        public const string Broker = "broker";
        public const string Agency = "agency";
        public const string Agent = "agent";
        public const string Admin = "admin";

        // الأدوار اللي ينفع تسجّل بنفسها (الموظف بدعوة، والأدمن مفيش تسجيل عام ليه)
        public static readonly string[] SelfRegistration = { Seeker, Owner, Broker, Agency };

        // الأدوار اللي ينفع تنشر عقارات (الموظف مستبعد لحد ما نحدد ازاي بيتسند له)
        public static readonly string[] CanPublish = { Owner, Broker, Agency };

        // [المكاتب والموظفين] الأدوار اللي تدخل لوحة العقارات (/Dashboard و /Owner): الناشرين + الموظف.
        // الموظف مش ناشر مستقل (فمش في CanPublish)، بيشتغل جوه المكتب بصلاحياته (OfficeAccessService).
        public static readonly string[] CanManageListings = { Owner, Broker, Agency, Agent };

        // الأدوار اللي ليها ملف مهني (broker_profiles)
        public static readonly string[] CanHaveBrokerProfile = { Broker, Agency };
    }
}
