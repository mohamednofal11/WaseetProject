using System.ComponentModel.DataAnnotations;

namespace WaseetProject.BLL.ViewModels.ChatViewModel
{
    public class ChatListItemViewModel
    {
        public int Id { get; set; }
        public int PropertyId { get; set; }
        public string PropertyTitle { get; set; } = string.Empty;
        public string OtherSideLabel { get; set; } = string.Empty;
        public string? LastMessage { get; set; }
        public DateTime LastActivity { get; set; }
        public int UnreadCount { get; set; }
    }

    public class ChatMessageViewModel
    {
        public int Id { get; set; }
        public string Body { get; set; } = string.Empty;
        public bool Mine { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ChatConversationViewModel
    {
        public int? Id { get; set; }
        public int PropertyId { get; set; }
        public string PropertyTitle { get; set; } = string.Empty;
        public string OtherSideLabel { get; set; } = string.Empty;
        public bool IsAdvertiser { get; set; }
        public List<ChatMessageViewModel> Messages { get; set; } = new();
        public int LastMessageId => Messages.Count == 0 ? 0 : Messages[^1].Id;
    }

    public class SendChatMessageViewModel
    {
        [Required(ErrorMessage = "اكتب رسالتك")]
        [StringLength(1000, ErrorMessage = "الرسالة لا تزيد عن 1000 حرف")]
        public string Body { get; set; } = string.Empty;
    }
}
