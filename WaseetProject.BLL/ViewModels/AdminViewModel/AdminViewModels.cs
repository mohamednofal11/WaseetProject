using System.ComponentModel.DataAnnotations;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.ViewModels.AdminViewModel
{
    public class AdminSidebarCounts
    {
        public int PendingListings { get; set; }
        public int PendingEdits { get; set; }
        public int VerificationRequests { get; set; }
        public int OpenReports { get; set; }
        public int UnreadNotifications { get; set; }
        public int PendingCompanies { get; set; }
        public int NewContactMessages { get; set; }
    }

    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public Dictionary<string, int> UsersByRole { get; set; } = new();
        public int BannedUsers { get; set; }
        public Dictionary<PropertyStatus, int> ListingsByStatus { get; set; } = new();
        public int TotalListings { get; set; }
        public int PendingListings { get; set; }
        public int PendingEdits { get; set; }
        public int VerificationRequests { get; set; }
        public int OpenReports { get; set; }
        public int Companies { get; set; }
        public int PaidCount { get; set; }
        public decimal PaidTotal { get; set; }
        public decimal PlatformProfit { get; set; }
    }

    public class AdminUserStatsViewModel
    {
        public int Total { get; set; }
        public int Seekers { get; set; }
        public int Owners { get; set; }
        public int Brokers { get; set; }
        public int Agencies { get; set; }
        public int Agents { get; set; }
        public int Admins { get; set; }
        public int Banned { get; set; }
    }

    public class BanUserViewModel
    {
        [Range(1, int.MaxValue)]
        public int UserId { get; set; }

        [Required(ErrorMessage = "سبب الإيقاف مطلوب")]
        [StringLength(500, ErrorMessage = "السبب لا يزيد عن 500 حرف")]
        public string Reason { get; set; } = string.Empty;
    }

    public class PendingEditItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string AdvertiserName { get; set; } = string.Empty;
        public string TypeName { get; set; } = string.Empty;
        public string AreaName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class VerificationRequestItemViewModel
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string? CompanyName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AdminCompanyItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public bool IsApproved { get; set; }
        public int? OwnerUserId { get; set; }
        public string? OwnerName { get; set; }
        public string? OwnerEmail { get; set; }
        public int AgentsCount { get; set; }
        public int ListingsCount { get; set; }
    }
}
