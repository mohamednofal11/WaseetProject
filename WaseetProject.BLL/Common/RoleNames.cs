namespace WaseetProject.BLL.Common
{
    public static class RoleNames
    {
        public const string Seeker = "seeker";
        public const string Owner = "owner";
        public const string Broker = "broker";
        public const string Agency = "agency";
        public const string Agent = "agent";
        public const string Admin = "admin";

        public static readonly string[] SelfRegistration = { Seeker, Owner, Broker, Agency };

        public static readonly string[] CanPublish = { Owner, Broker, Agency };

        public static readonly string[] CanManageListings = { Owner, Broker, Agency, Agent };

        public static readonly string[] CanHaveBrokerProfile = { Broker, Agency };
    }
}
