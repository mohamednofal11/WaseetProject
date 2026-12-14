using System.ComponentModel.DataAnnotations;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.ViewModels.InquiryViewModel
{
    public class SendInquiryViewModel
    {
        [Required, Range(1, int.MaxValue, ErrorMessage = "العقار غير صالح")]
        public int PropertyId { get; set; }

        [Required(ErrorMessage = "اكتب رسالتك")]
        [StringLength(1000, MinimumLength = 5, ErrorMessage = "الرسالة لازم تكون من 5 لـ 1000 حرف")]
        public string Message { get; set; } = string.Empty;
    }

    public class InquiryItemViewModel
    {
        public int Id { get; set; }
        public string Message { get; set; } = string.Empty;
        public InquiryStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public string SenderName { get; set; } = string.Empty;
        public string? SenderPhone { get; set; }
        public string SenderEmail { get; set; } = string.Empty;

        public int PropertyId { get; set; }
        public string PropertyTitle { get; set; } = string.Empty;
    }

    public class InquiriesInboxViewModel
    {
        public List<InquiryItemViewModel> Items { get; set; } = new();
        public InquiryStatus? Status { get; set; }
        public Dictionary<InquiryStatus, int> Counts { get; set; } = new();
        public int AllCount { get; set; }
    }
}