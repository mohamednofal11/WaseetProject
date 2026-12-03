using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Common;
using WaseetProject.Extensions;
using WaseetProject.Models;

namespace WaseetProject.Controllers
{
    // أساس كل الـ Controllers: فيه CurrentUserId و CurrentRole
    // و FailureResult بيحوّل فشل الـ Service لرد مناسب (404 / 403 / 401)
    public abstract class BaseController : Controller
    {
        // Id المستخدم الحالي (بس في الـ Actions اللي عليها [Authorize])
        protected int CurrentUserId => User.GetRequiredUserId();

        // Id المستخدم الحالي أو null لو زائر (للصفحات العامة)
        protected int? CurrentUserIdOrNull => User.GetUserId();

        protected string? CurrentRole => User.GetRole();

        // صفحة 404 ودودة بدل صفحة بيضا
        protected IActionResult MissingPage(string title, string message)
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
            return View("~/Views/Shared/Missing.cshtml", new MissingPageViewModel(title, message));
        }

        protected IActionResult FailureResult(ServiceResult result)
        {
            return result.Kind switch
            {
                ServiceErrorKind.Unauthorized => Challenge(),
                ServiceErrorKind.Forbidden => Forbid(),
                ServiceErrorKind.NotFound => NotFound(),
                _ => StatusCode(result.ToStatusCode()),
            };
        }
    }
}
