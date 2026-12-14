using System.ComponentModel.DataAnnotations;

namespace WaseetProject.DAL.Entities
{
    public class InquiryMessage : BaseEntity
    {
        public int InquiryId { get; set; }
        public Inquiry Inquiry { get; set; } = null!;

        public int SenderId { get; set; }
        public User Sender { get; set; } = null!;

        [Required, MaxLength(1000)]
        public string Body { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ReadAt { get; set; }
    }
}
