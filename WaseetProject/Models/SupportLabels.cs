using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.Models
{
    public static class SupportLabels
    {
        public static string Status(ContactMessageStatus status) => status switch
        {
            ContactMessageStatus.New => "جديدة",
            ContactMessageStatus.InProgress => "قيد المتابعة",
            ContactMessageStatus.Resolved => "تم الحل",
            _ => "—",
        };

        public static string Css(ContactMessageStatus status) => status switch
        {
            ContactMessageStatus.New => "ad-status--warn",
            ContactMessageStatus.InProgress => "ad-status--muted",
            ContactMessageStatus.Resolved => "ad-status--ok",
            _ => "ad-status--muted",
        };
    }
}
