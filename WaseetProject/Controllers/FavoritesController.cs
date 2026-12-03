using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.FavoriteViewModel;
using WaseetProject.Extensions;

namespace WaseetProject.Controllers
{
    // المفضلة: صفحة العرض + زرار القلب
    public class FavoritesController : BaseController
    {
        private readonly ISeekerService seekerService;

        public FavoritesController(ISeekerService _seekerService)
        {
            seekerService = _seekerService;
        }

        // الزائر بيشوف رسالة "سجّل دخولك" بدل redirect
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new FavoritesListViewModel();

            if (User.IsAuthenticatedUser())
            {
                model.Items = await seekerService.GetFavoritesAsync(CurrentUserId);
                model.TotalCount = model.Items.Count;
            }

            return View(model);
        }

        // POST /Favorites/Toggle (propertyId + returnUrl)
        // الزائر بيتحوّل لصفحة الدخول وبعدها يرجع لنفس الصفحة
        [HttpPost]
        public async Task<IActionResult> Toggle(int propertyId, string? returnUrl)
        {
            var back = Url.IsLocalUrl(returnUrl) ? returnUrl! : Url.Action(nameof(Index))!;

            if (!User.IsAuthenticatedUser())
                return RedirectToAction("Login", "Account", new { returnUrl = back });

            var isFavorite = await seekerService.ToggleFavoriteAsync(CurrentUserId, propertyId);

            if (isFavorite == null)
                TempData["Error"] = "العقار غير متاح حاليًا.";
            else if (isFavorite == true)
                TempData["Success"] = "تم حفظ العقار في المفضلة.";
            else
                TempData["Success"] = "تمت إزالة العقار من المفضلة.";

            return LocalRedirect(back);
        }
    }
}
