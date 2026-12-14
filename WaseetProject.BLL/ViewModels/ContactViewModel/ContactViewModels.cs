using System.ComponentModel.DataAnnotations;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.ViewModels.ContactViewModel
{
    public class ContactFormViewModel
    {
        [StringLength(100, ErrorMessage = "الاسم لا يزيد عن 100 حرف")]
        public string? Name { get; set; }

        [EmailAddress(ErrorMessage = "أدخل بريدًا إلكترونيًا صحيحًا")]
        [StringLength(120, ErrorMessage = "البريد لا يزيد عن 120 حرف")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "اختار الموضوع")]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "اكتب وصف المشكلة")]
        [StringLength(2000, MinimumLength = 20, ErrorMessage = "الوصف من 20 إلى 2000 حرف")]
        public string Body { get; set; } = string.Empty;

        public bool IsSignedIn { get; set; }
    }

    public class ContactMessageItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public ContactMessageStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public bool IsRegistered { get; set; }
        public string? RoleName { get; set; }
        public int UnreadReplies { get; set; }
        public DateTime LastActivity { get; set; }
        public List<SupportReplyViewModel> Replies { get; set; } = new();
        public int LastReplyId => Replies.Count == 0 ? 0 : Replies[^1].Id;
        public bool IsClosed => Status == ContactMessageStatus.Resolved;
        public bool CanChat => IsRegistered && !IsClosed;
    }

    public class SupportReplyViewModel
    {
        public int Id { get; set; }
        public string Body { get; set; } = string.Empty;
        public bool IsFromAdmin { get; set; }
        public bool Mine { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SupportRepliesViewModel
    {
        public List<SupportReplyViewModel> Replies { get; set; } = new();
        public bool Closed { get; set; }
    }

    public class SupportReplyFormViewModel
    {
        [Required(ErrorMessage = "اكتب رسالتك الأول.")]
        [StringLength(2000, ErrorMessage = "الرسالة لا تزيد عن 2000 حرف.")]
        public string Body { get; set; } = string.Empty;
    }

    public class ContactMessagesPageViewModel
    {
        public List<ContactMessageItemViewModel> Items { get; set; } = new();
        public ContactMessageStatus? Status { get; set; }
        public int NewCount { get; set; }
        public int InProgressCount { get; set; }
        public int ResolvedCount { get; set; }
        public int TotalCount { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public int TotalPages => PageSize <= 0 ? 1 : Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
    }
}
