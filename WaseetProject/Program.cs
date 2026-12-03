using Microsoft.EntityFrameworkCore;
using WaseetProject.BLL.Services.Classes;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Repository.Classes;
using WaseetProject.DAL.Repository.Interfaces;
using WaseetProject.Data;
using WaseetProject.Security;
using WaseetProject.Storage;

namespace WaseetProject
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // حماية الـ POST/PUT/DELETE من CSRF في كل الـ MVC
            builder.Services.AddControllersWithViews(options =>
                options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute()));
            builder.Services.AddDbContext<WaseetDbContext>(option =>
            option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddScoped<IPropertyRepository, PropertyRepository>();
            builder.Services.AddScoped(typeof(IGenaricRepository<>), typeof(GenaricRepository<>));
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IRoleRepository, RoleRepository>();
            builder.Services.AddScoped<ILookupRepository, LookupRepository>();
            builder.Services.AddScoped<IFavoriteRepository, FavoriteRepository>();
            builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();

            builder.Services.AddSingleton<IPasswordHasherService, IdentityPasswordHasherService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<ILookupService, LookupService>();
            builder.Services.AddScoped<ISeekerService, SeekerService>();
            builder.Services.AddScoped<IOwnerService, OwnerService>();
            builder.Services.AddScoped<IAdminPropertyService, AdminPropertyService>();
            builder.Services.AddScoped<IAdminUserService, AdminUserService>();
            builder.Services.AddScoped<ICompanyService, CompanyService>();
            builder.Services.AddScoped<IDashboardService, DashboardService>();
            builder.Services.AddScoped<IEmployeeService, EmployeeService>();
            builder.Services.AddScoped<IOfficeAccessService, OfficeAccessService>();

            // حماية تخمين كلمة المرور + رفع الأفاتار
            builder.Services.AddMemoryCache();
            builder.Services.AddSingleton<ILoginAttemptTracker, LoginAttemptTracker>();
            builder.Services.AddSingleton<IAvatarStorage, AvatarStorage>();
            builder.Services.AddSingleton<ILogoStorage, LogoStorage>();

            // الكوكي والـ policies
            builder.Services.AddWaseetAuth(builder.Environment);

            var app = builder.Build();

            // أول تشغيل: migrate وملء القوايم الأساسية (أدوار / تصنيفات / أنواع / مناطق)
            using (var scope = app.Services.CreateScope())
            {
                var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
                try
                {
                    await DbSeeder.SeedAsync(scope.ServiceProvider);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "فشل تجهيز الداتابيز. راجع ConnectionStrings:DefaultConnection في appsettings.json.");
                }
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            // ملفات wwwroot الثابتة (CSS / JS / صور) بس، كل الصفحات MVC Views
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            await app.RunAsync();
        }
    }
}
