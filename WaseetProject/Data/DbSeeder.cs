using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities;

namespace WaseetProject.Data
{
    // أول تشغيل: بيعمل Migrate للداتابيز وبيملا القوايم الأساسية بس (الأدوار / التصنيفات / الأنواع / المناطق)
    public static class DbSeeder
    {
        // حسابات الديمو اللي كانت بتتزرع قبل كده (مع إعلاناتها). بتتمسح من الداتابيز عند التشغيل.
        private static readonly string[] LegacyDemoEmails =
        {
            "elmalky@gmail.com",
            "elmalky-owner@gmail.com",
            "elmalky-broker@gmail.com",
            "elmalky-agency@gmail.com",
            "elmalky-agent@gmail.com",
            "elmalky-admin@gmail.com",
        };

        public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
        {
            var db = services.GetRequiredService<WaseetDbContext>();
            var log = services.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

            await db.Database.MigrateAsync(ct);

            await PurgeLegacyDemoDataAsync(db, log, ct);
            await SeedReferenceDataAsync(db, log, ct);
            await BootstrapAdminAsync(services, db, log, ct);
        }

        // القوايم الأساسية (مش بيانات تجريبية: الموقع مبيشتغلش من غيرها)

        private static async Task SeedReferenceDataAsync(WaseetDbContext db, ILogger log, CancellationToken ct)
        {
            if (!await db.Roles.AnyAsync(ct))
            {
                // Role.Name = الـ slug (الكود بيقارن بيه).
                foreach (var name in new[] { "owner", "agency", "broker", "seeker", "agent", "admin" })
                    db.Roles.Add(new Role { Name = name });
                await db.SaveChangesAsync(ct);
                log.LogInformation("تم إضافة الأدوار.");
            }

            if (!await db.PropertyCategories.AnyAsync(ct))
            {
                db.PropertyCategories.AddRange(
                    new PropertyCategory { Name = "سكني", SortOrder = 1 },
                    new PropertyCategory { Name = "تجاري", SortOrder = 2 },
                    new PropertyCategory { Name = "إداري", SortOrder = 3 },
                    new PropertyCategory { Name = "أراضي", SortOrder = 4 });
                await db.SaveChangesAsync(ct);
            }

            if (!await db.PropertyTypes.AnyAsync(ct))
            {
                var categories = await db.PropertyCategories.ToDictionaryAsync(c => c.Name, c => c.Id, ct);
                db.PropertyTypes.AddRange(
                    new PropertyType { Name = "شقة", CategoryId = categories["سكني"], ImageUrl = "https://images.unsplash.com/photo-1705321963943-de94bb3f0dd3?auto=format&fit=crop&w=1200&q=85" },
                    new PropertyType { Name = "فيلا", CategoryId = categories["سكني"], ImageUrl = "https://images.unsplash.com/photo-1568899380839-bba35e99fbe3?auto=format&fit=crop&w=1200&q=85" },
                    new PropertyType { Name = "محل تجاري", CategoryId = categories["تجاري"], ImageUrl = "https://images.unsplash.com/photo-1600210492486-724fe5c67fb0?auto=format&fit=crop&w=1200&q=85" },
                    new PropertyType { Name = "مكتب إداري", CategoryId = categories["إداري"], ImageUrl = "https://images.unsplash.com/photo-1689043528099-2ba014dd7c64?auto=format&fit=crop&w=1200&q=85" },
                    new PropertyType { Name = "أرض", CategoryId = categories["أراضي"], ImageUrl = "https://images.unsplash.com/photo-1780303009859-c08cdf9c4f4c?auto=format&fit=crop&w=1200&q=85" });
                await db.SaveChangesAsync(ct);
            }

            if (!await db.Areas.AnyAsync(ct))
            {
                db.Areas.AddRange(
                    new Area { Name = "الحي المتميز", IsActive = true },
                    new Area { Name = "المنطقة الأولى", IsActive = true },
                    new Area { Name = "المنطقة الثانية", IsActive = true },
                    new Area { Name = "المنطقة الثالثة", IsActive = true });
                await db.SaveChangesAsync(ct);
            }
        }

        // تنضيف الديمو القديم

        // بيمسح حسابات الديمو القديمة + إعلاناتها وصورها ومفضلتها ورسائلها
        // بيمسح بس الحسابات اللي بريدها في LegacyDemoEmails فأي مستخدم حقيقي مبيتأثرش
        private static async Task PurgeLegacyDemoDataAsync(WaseetDbContext db, ILogger log, CancellationToken ct)
        {
            var demoUserIds = await db.Users
                .Where(u => LegacyDemoEmails.Contains(u.Email))
                .Select(u => u.Id)
                .ToListAsync(ct);
            if (demoUserIds.Count == 0) return;

            var demoPropertyIds = await db.Properties
                .Where(p => demoUserIds.Contains(p.UserId))
                .Select(p => p.Id)
                .ToListAsync(ct);

            await using var tx = await db.Database.BeginTransactionAsync(ct);

            await db.Favorites.Where(f => demoUserIds.Contains(f.UserId) || demoPropertyIds.Contains(f.PropertyId)).ExecuteDeleteAsync(ct);
            await db.Inquiries.Where(i => demoUserIds.Contains(i.SenderId) || demoUserIds.Contains(i.ReceiverId)).ExecuteDeleteAsync(ct);
            await db.PropertyImages.Where(i => demoPropertyIds.Contains(i.PropertyId)).ExecuteDeleteAsync(ct);
            await db.Properties.Where(p => demoPropertyIds.Contains(p.Id)).ExecuteDeleteAsync(ct);
            await db.BrokerProfiles.Where(b => demoUserIds.Contains(b.UserId)).ExecuteDeleteAsync(ct);
            await db.Users.Where(u => demoUserIds.Contains(u.Id)).ExecuteDeleteAsync(ct);

            await tx.CommitAsync(ct);
            log.LogWarning("تم مسح بيانات الديمو القديمة: {Users} حساب، {Properties} عقار.", demoUserIds.Count, demoPropertyIds.Count);
        }

        // أول مشرف حقيقي

        // لو مفيش أي مشرف في الداتابيز وفيه Admin:Email و Admin:Password في الإعدادات بيتعمل حساب
        // الباسورد من user-secrets أو متغيّر بيئة (Admin__Password) مش من appsettings.json
        private static async Task BootstrapAdminAsync(IServiceProvider services, WaseetDbContext db, ILogger log, CancellationToken ct)
        {
            var config = services.GetRequiredService<IConfiguration>();
            var email = config["Admin:Email"]?.Trim().ToLowerInvariant();
            var password = config["Admin:Password"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password)) return;

            var adminRole = await db.Roles.FirstOrDefaultAsync(r => r.Name == "admin", ct);
            if (adminRole is null) return;
            if (await db.Users.AnyAsync(u => u.RoleId == adminRole.Id, ct)) return;

            if (password.Length < 10)
            {
                log.LogError("Admin:Password قصير (أقل من 10). لم يتم إنشاء المشرف.");
                return;
            }

            var admin = new User
            {
                FullName = string.IsNullOrWhiteSpace(config["Admin:FullName"]) ? "مشرف وسيط" : config["Admin:FullName"]!.Trim(),
                Email = email,
                RoleId = adminRole.Id,
                IsActive = true,
                IsVerified = true,
                CreatedAt = DateTime.Now,
            };
            admin.PasswordHash = new PasswordHasher<User>().HashPassword(admin, password);
            db.Users.Add(admin);
            await db.SaveChangesAsync(ct);
            log.LogInformation("تم إنشاء حساب المشرف الأول: {Email}", email);
        }
    }
}
