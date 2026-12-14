using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Common;
using WaseetProject.Extensions;
using WaseetProject.Models;

namespace WaseetProject.Controllers
{
    public abstract class BaseController : Controller
    {
        protected int CurrentUserId => User.GetRequiredUserId();

        protected int? CurrentUserIdOrNull => User.GetUserId();

        protected string? CurrentRole => User.GetRole();

        protected void Toast(string type, string message)
        {
            TempData["Toast"] = $"{type}|{message}";
        }

        protected void ToastResult(ServiceResult result, string successMessage)
        {
            if (result.Succeeded) Toast("success", successMessage);
            else Toast("error", result.Error ?? "حدث خطأ غير متوقع. حاول مرة أخرى.");
        }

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
