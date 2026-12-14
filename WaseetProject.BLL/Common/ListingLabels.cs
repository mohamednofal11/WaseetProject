using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.Common
{
    public static class ListingLabels
    {
        public static string Type(ListingType type) => type == ListingType.Rent ? "للإيجار" : "للبيع";

        public static string Rent(RentPeriod? period) => period switch
        {
            RentPeriod.Daily => "يومي",
            RentPeriod.Monthly => "شهري",
            RentPeriod.Yearly => "سنوي",
            _ => "—",
        };

        public static string Finishing(FinishingType? finishing) => finishing switch
        {
            FinishingType.Unfinished => "بدون تشطيب",
            FinishingType.SemiFinished => "نصف تشطيب",
            FinishingType.FullyFinished => "لوكس",
            FinishingType.Luxury => "سوبر لوكس",
            _ => "—",
        };

        public static string Role(string? role) => role switch
        {
            RoleNames.Owner => "مالك",
            RoleNames.Broker => "سمسار",
            RoleNames.Agency => "مكتب عقاري",
            RoleNames.Agent => "موظف مكتب",
            RoleNames.Seeker => "باحث",
            RoleNames.Admin => "مشرف",
            _ => role ?? "—",
        };
    }
}
