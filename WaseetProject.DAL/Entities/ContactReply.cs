using System.ComponentModel.DataAnnotations;

namespace WaseetProject.DAL.Entities
{
    public class ContactReply : BaseEntity
    {
        public int ContactMessageId { get; set; }
        public ContactMessage ContactMessage { get; set; } = null!;
        public int? SenderId { get; set; }
        public User? Sender { get; set; }
        public bool IsFromAdmin { get; set; }
        [Required, MaxLength(2000)]
        public string Body { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ReadAt { get; set; }
    }
}
