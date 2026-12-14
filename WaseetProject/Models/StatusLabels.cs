using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.Models
{
    public static class StatusLabels
    {
        public static string Property(PropertyStatus status) => status switch
        {
            PropertyStatus.Pending => "قيد المراجعة",
            PropertyStatus.Available => "منشور",
            PropertyStatus.Rejected => "مرفوض",
            PropertyStatus.Expired => "منتهي",
            PropertyStatus.Sold => "تم البيع",
            PropertyStatus.Rented => "تم التأجير",
            PropertyStatus.Reserved => "محجوز (تم الشراء عبر وسيط)",
            PropertyStatus.Suspended => "موقوف",
            _ => status.ToString(),
        };

        public static string BadgeClass(PropertyStatus status) => status switch
        {
            PropertyStatus.Available => "w-badge--approved",
            PropertyStatus.Pending => "w-badge--pending",
            PropertyStatus.Rejected => "w-badge--rejected",
            PropertyStatus.Suspended => "w-badge--rejected",
            _ => "w-badge--expired",
        };

        public static bool IsEditable(PropertyStatus status) =>
            status is PropertyStatus.Pending or PropertyStatus.Available or PropertyStatus.Rejected;

        public static readonly PropertyStatus[] Tabs =
        {
            PropertyStatus.Available, PropertyStatus.Pending, PropertyStatus.Rejected,
            PropertyStatus.Suspended, PropertyStatus.Sold, PropertyStatus.Rented, PropertyStatus.Reserved, PropertyStatus.Expired,
        };
    }
}
