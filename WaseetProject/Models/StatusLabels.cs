using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.Models
{
    // تسميات وألوان حالات الإعلان (بتتستخدم في لوحة الناشر ولوحة الأدمن)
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
            _ => status.ToString(),
        };

        public static string BadgeClass(PropertyStatus status) => status switch
        {
            PropertyStatus.Available => "w-badge--approved",
            PropertyStatus.Pending => "w-badge--pending",
            PropertyStatus.Rejected => "w-badge--rejected",
            _ => "w-badge--expired",
        };

        // المرفوض والمعلّق والمنشور بس هم اللي ينفع يتعدّلوا
        public static bool IsEditable(PropertyStatus status) =>
            status is PropertyStatus.Pending or PropertyStatus.Available or PropertyStatus.Rejected;

        public static readonly PropertyStatus[] Tabs =
        {
            PropertyStatus.Available, PropertyStatus.Pending, PropertyStatus.Rejected,
            PropertyStatus.Sold, PropertyStatus.Rented, PropertyStatus.Expired,
        };
    }
}
