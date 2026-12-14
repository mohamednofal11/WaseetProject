using System.ComponentModel.DataAnnotations;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.DAL.Entities
{
    public class ContactMessage : BaseEntity
    {
        public int? UserId { get; set; }
        public User? User { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; } = null!;
        [Required, MaxLength(120)]
        public string Email { get; set; } = null!;
        [Required, MaxLength(50)]
        public string Subject { get; set; } = null!;
        [Required, MaxLength(2000)]
        public string Body { get; set; } = null!;
        public ContactMessageStatus Status { get; set; } = ContactMessageStatus.New;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ResolvedAt { get; set; }
        public int? ResolvedByUserId { get; set; }
        public ICollection<ContactReply> Replies { get; set; } = new List<ContactReply>();
    }
}
