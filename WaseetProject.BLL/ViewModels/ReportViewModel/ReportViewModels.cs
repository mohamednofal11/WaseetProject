using System.ComponentModel.DataAnnotations;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.ViewModels.ReportViewModel
{
    public class CreateReportViewModel
    {
        [Range(1, int.MaxValue)]
        public int PropertyId { get; set; }

        [Required(ErrorMessage = "اختر سبب البلاغ")]
        [StringLength(100)]
        public string Reason { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "التفاصيل لا تزيد عن 500 حرف")]
        public string? Details { get; set; }
    }

    public class ReportItemViewModel
    {
        public int Id { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string? Details { get; set; }
        public ReportStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public string ReporterName { get; set; } = string.Empty;
        public int? PropertyId { get; set; }
        public string? PropertyTitle { get; set; }
        public PropertyStatus? PropertyStatus { get; set; }
        public int? ReportedUserId { get; set; }
        public string? ReportedUserName { get; set; }
    }

    public class AdminReportsViewModel
    {
        public List<ReportItemViewModel> Items { get; set; } = new();
        public ReportStatus? Status { get; set; }
        public int NewCount { get; set; }
        public int ResolvedCount { get; set; }
    }
}
