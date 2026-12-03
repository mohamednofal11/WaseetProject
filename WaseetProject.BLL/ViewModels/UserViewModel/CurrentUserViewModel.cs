namespace WaseetProject.BLL.ViewModels.UserViewModel
{
    // من غير PasswordHash عن قصد
    public class CurrentUserViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? AvatarUrl { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; } = null!;
        public bool IsVerified { get; set; }
    }
}
