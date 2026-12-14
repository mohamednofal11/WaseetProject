using System.ComponentModel.DataAnnotations;

namespace WaseetProject.DAL.Entities
{
    public class PhoneVerificationCode : BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        [Required, MaxLength(20)]
        public string Phone { get; set; } = null!;

        [Required, MaxLength(64)]
        public string CodeHash { get; set; } = null!;

        public int Attempts { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime? UsedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}