using WaseetProject.BLL.ViewModels.PropertyViewModel;

namespace WaseetProject.BLL.ViewModels.UserViewModel
{
    public class AdvertiserProfileViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string? AvatarUrl { get; set; }
        // لوجو المكتب (لو المعلن مكتب وله لوجو)
        public string? LogoUrl { get; set; }
        public string RoleName { get; set; } = null!;
        public bool IsVerified { get; set; }
        public DateTime JoinedAt { get; set; }

        public string? Bio { get; set; }
        public string? Phone { get; set; }
        public string? Whatsapp { get; set; }

        public int PropertiesCount { get; set; }
        public List<PropertyCardViewModel> Properties { get; set; } = new();
    }
}