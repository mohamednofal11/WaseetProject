namespace WaseetProject.BLL.ViewModels.CompanyViewModel
{
    public class CompanyDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? LogoUrl { get; set; }
        public bool IsApproved { get; set; }
    }
}
