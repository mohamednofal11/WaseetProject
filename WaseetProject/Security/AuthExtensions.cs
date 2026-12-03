using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.Extensions;

namespace WaseetProject.Security
{
    public static class AuthExtensions
    {
        // الكوكي والـ policies
        // الكوكي بيتراجع على الداتابيز في كل request، فلو الحساب اتوقف أو اتمسح أو دوره اتغيّر الجلسة بتتبطل
        public static IServiceCollection AddWaseetAuth(this IServiceCollection services, IHostEnvironment env)
        {
            services
                .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.Cookie.Name = "Waseet.Auth";
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SameSite = SameSiteMode.Lax;
                    options.Cookie.SecurePolicy = env.IsDevelopment()
                        ? CookieSecurePolicy.SameAsRequest
                        : CookieSecurePolicy.Always;

                    options.LoginPath = "/Account/Login";
                    options.AccessDeniedPath = "/Account/AccessDenied";
                    options.ReturnUrlParameter = "returnUrl";

                    options.ExpireTimeSpan = TimeSpan.FromHours(8);
                    options.SlidingExpiration = true;

                    options.Events = new CookieAuthenticationEvents
                    {
                        OnValidatePrincipal = ValidatePrincipalAsync,
                    };
                });

            services.AddAuthorization(Policies.Register);
            return services;
        }

        private static async Task ValidatePrincipalAsync(CookieValidatePrincipalContext context)
        {
            var userId = context.Principal?.GetUserId();
            var role = context.Principal?.GetRole();

            if (userId is null || role is null)
            {
                await RejectAsync(context);
                return;
            }

            var auth = context.HttpContext.RequestServices.GetRequiredService<IAuthService>();
            var current = await auth.GetCurrentUserAsync(userId.Value, context.HttpContext.RequestAborted);

            if (current is null || !string.Equals(current.RoleName, role, StringComparison.Ordinal))
                await RejectAsync(context);
        }

        private static async Task RejectAsync(CookieValidatePrincipalContext context)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}
