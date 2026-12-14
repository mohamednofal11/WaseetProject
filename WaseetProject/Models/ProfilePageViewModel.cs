using Microsoft.AspNetCore.Mvc.ModelBinding;
using WaseetProject.BLL.ViewModels.UserViewModel;

namespace WaseetProject.Models
{
    public class ProfilePageViewModel
    {
        [BindNever]
        public UserProfileViewModel? Profile { get; set; }

        public EditProfileViewModel Form { get; set; } = new();
    }
}
