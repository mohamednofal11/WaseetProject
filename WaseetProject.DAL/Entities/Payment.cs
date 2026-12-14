using System.ComponentModel.DataAnnotations;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.DAL.Entities
{
    public class Payment : BaseEntity
    {
        public int PropertyId { get; set; }
        public Property Property { get; set; } = null!;

        public int BuyerId { get; set; }
        public User Buyer { get; set; } = null!;

        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        [Required, MaxLength(20)]
        public string Reference { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? PaidAt { get; set; }

        [MaxLength(4)]
        public string? CardLast4 { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal NetToAdvertiser { get; set; }
    }
}
