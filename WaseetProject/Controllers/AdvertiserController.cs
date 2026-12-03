 using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Common;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.Extensions;

namespace WaseetProject.Controllers
{
    // صفحة المعلن العامة (ملفه وعقاراته المنشورة)
    public class AdvertiserController : BaseController
    {
        private readonly IUserService users;

        public AdvertiserController(IUserService _users)
        {
            users = _users;
        }

        // GET /Advertiser/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var result = await users.GetAdvertiserProfileAsync(id, CurrentUserIdOrNull, ct);
            if (!result.Succeeded)
            {
                return result.Kind == ServiceErrorKind.NotFound
                    ? MissingPage("المعلن غير متاح", "تحقّق من الرابط أو تصفح العقارات المتاحة.")
                    : FailureResult(result);
            }

            return View(result.Value);
        }
    }
}
