using System.ComponentModel.DataAnnotations;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.DAL.Entities
{
    public class Report : BaseEntity
    {
        public int ReporterId { get; set; }
        public User Reporter { get; set; } = null!;

        public int? PropertyId { get; set; }
        public Property? Property { get; set; }

        public int? ReportedUserId { get; set; }
        public User? ReportedUser { get; set; }

        [Required, MaxLength(100)]
        public string Reason { get; set; } = null!;

        [MaxLength(500)]
        public string? Details { get; set; }

        public ReportStatus Status { get; set; } = ReportStatus.New;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ResolvedAt { get; set; }
        public int? ResolvedByUserId { get; set; }
    }
}
