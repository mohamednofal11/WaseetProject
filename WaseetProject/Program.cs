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

            builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
            builder.Services.AddScoped<INotificationService, NotificationService>();
            builder.Services.AddScoped<IInquiryRepository, InquiryRepository>();
            builder.Services.AddScoped<IInquiryService, InquiryService>();
            builder.Services.AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>();
            builder.Services.AddScoped<IPasswordResetService, PasswordResetService>();
            builder.Services.AddSingleton<IEmailSender, WaseetProject.Email.LogEmailSender>();
            builder.Services.AddScoped<IPhoneVerificationCodeRepository, PhoneVerificationCodeRepository>();
            builder.Services.AddScoped<IPhoneVerificationService, PhoneVerificationService>();
            builder.Services.AddSingleton<IOtpSender, WaseetProject.Otp.LogOtpSender>();

            builder.Services.AddScoped<IAdminRepository, AdminRepository>();
            builder.Services.AddScoped<IChatRepository, ChatRepository>();
            builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
            builder.Services.AddScoped<IReportRepository, ReportRepository>();
            builder.Services.AddScoped<IAdminPanelService, AdminPanelService>();
            builder.Services.AddScoped<IChatService, ChatService>();
            builder.Services.AddScoped<IPaymentService, PaymentService>();
            builder.Services.AddScoped<IReportService, ReportService>();
            builder.Services.AddScoped<IContactMessageRepository, ContactMessageRepository>();
            builder.Services.AddScoped<IContactService, ContactService>();
            builder.Services.AddMemoryCache();

            builder.Services.AddMemoryCache();
            builder.Services.AddSingleton<ILoginAttemptTracker, LoginAttemptTracker>();
            builder.Services.AddSingleton<IAvatarStorage, AvatarStorage>();
            builder.Services.AddSingleton<ILogoStorage, LogoStorage>();

            builder.Services.AddWaseetAuth(builder.Environment);

            var app = builder.Build();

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

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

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
