namespace WaseetProject.BLL.ViewModels.NotificationViewModel
{
    public class NotificationItemViewModel
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Body { get; set; }
        public string? TargetUrl { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class NotificationsListViewModel
    {
        public List<NotificationItemViewModel> Items { get; set; } = new();
        public int UnreadCount { get; set; }
    }
}