using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.UserViewModel;

namespace WaseetProject.Controllers
{
    [AllowAnonymous]
    public class PasswordController : BaseController
    {
        private readonly IPasswordResetService reset;
        private readonly IConfiguration config;
        private readonly IWebHostEnvironment env;

        public PasswordController(IPasswordResetService _reset, IConfiguration _config, IWebHostEnvironment _env)
        {
            reset = _reset;
            config = _config;
            env = _env;
        }

        
        private bool Available => WaseetProject.Email.EmailSettings.PasswordResetAvailable(config, env);

        [HttpGet]
        public IActionResult Forgot()
        {
            ViewData["ResetUnavailable"] = !Available;
            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Forgot(ForgotPasswordViewModel model, CancellationToken ct)
        {
            if (!Available)
            {
                ViewData["ResetUnavailable"] = true;
                return View(new ForgotPasswordViewModel());
            }

            if (!ModelState.IsValid)
                return View(model);

            await reset.RequestAsync(
                model.Email,
                token => Url.Action(nameof(Reset), "Password", new { token }, Request.Scheme)!,
                ct);

            TempData["ResetSent"] = true;
            return RedirectToAction(nameof(Forgot));
        }

        [HttpGet]
        public async Task<IActionResult> Reset(string? token, CancellationToken ct)
        {
            Response.Headers["Referrer-Policy"] = "no-referrer";

            if (string.IsNullOrWhiteSpace(token) || !await reset.IsValidTokenAsync(token, ct))
                return View("ResetInvalid");

            return View(new ResetPasswordViewModel { Token = token });
        }

        [HttpPost]
        public async Task<IActionResult> Reset(ResetPasswordViewModel model, CancellationToken ct)
        {
            Response.Headers["Referrer-Policy"] = "no-referrer";

            if (!ModelState.IsValid)
                return View(model);

            var result = await reset.ResetAsync(model, ct);
            if (!result.Succeeded)
                return View("ResetInvalid");

            TempData["Success"] = "اتغيرت كلمة المرور. سجّل دخولك بالكلمة الجديدة.";
            return RedirectToAction("Login", "Account");
        }
    }
}