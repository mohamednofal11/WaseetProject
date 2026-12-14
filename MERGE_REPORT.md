# تقرير الدمج: شغل «الشخص 4» جوه آخر نسخة من الفريق

- **الأساس:** `team` (آخر نسخة من الفريق). **الناتج:** `merged`.
- `team` و`mine` **ما اتلمسوش**. قبل البداية اتأكدت إن `merged` مطابق لـ `team` بالظبط (غير `bin` و`obj` و`.vs` و`.idea`).
- ملاحظة: `mine` فيه **فولدر ملفاتي بس** (`Waseet-person4-final`) مش نسخة كاملة من المشروع، فاتأكدت إن الفريق ما لمسش ملفات (ب) بإني قارنت نسخة الفريق بنسختي: لو الفرق كله سطوري المكتوبة في `اقرأني.md` بس، يبقى الفريق ما عدّلش فيها.
- **ما اتنسختش:** Migrations بتاعتي، ولا `WaseetDbContextModelSnapshot.cs`، ولا `appsettings.Development.json`.

---

## 1. ملفات جديدة اتنسخت من عندي (43 ملف)

**DAL**
- `Entities/Notification.cs`، `Entities/PasswordResetToken.cs`، `Entities/PhoneVerificationCode.cs`
- `Configurations/NotificationConfiguration.cs`، `PasswordResetTokenConfiguration.cs`، `PhoneVerificationCodeConfiguration.cs`
- `Repository/Interfaces/I{Notification,Inquiry,PasswordResetToken,PhoneVerificationCode}Repository.cs`
- `Repository/Classes/{Notification,Inquiry,PasswordResetToken,PhoneVerificationCode}Repository.cs`

**BLL**
- `Common/NotificationTypes.cs`
- `Services/Interfaces/I{Notification,Inquiry,PasswordReset,PhoneVerification}Service.cs`، `IEmailSender.cs`، `IOtpSender.cs`
- `Services/Classes/{Notification,Inquiry,PasswordReset,PhoneVerification}Service.cs`
- `ViewModels/NotificationViewModel/NotificationViewModels.cs`، `ViewModels/InquiryViewModel/InquiryViewModels.cs`
- `ViewModels/UserViewModel/ForgotPasswordViewModel.cs`، `ResetPasswordViewModel.cs`

**PL**
- `Controllers/{Notifications,Inquiries,Password}Controller.cs`
- `ViewComponents/NotificationBellViewComponent.cs`، `Views/Shared/Components/NotificationBell/Default.cshtml`
- `Views/Notifications/Index.cshtml`، `Views/Inquiries/Index.cshtml`، `Views/Password/{Forgot,Reset,ResetInvalid}.cshtml`
- `Email/LogEmailSender.cs`، `OTP/LogOtpSender.cs`
- `wwwroot/css/pages/notifications.css`، `wwwroot/css/pages/inquiries.css`

**ملفات جديدة اتعملت في الدمج (مش من عندي ولا من الفريق):**
- `WaseetProject/Email/EmailSettings.cs` (إعداد `Email:Enabled`، شوف القسم 5)
- `WaseetProject/appsettings.Production.example.json`، `DEPLOY_MONSTERASP.md`، `MERGE_REPORT.md`
- `WaseetProject.DAL/Migrations/20261204141747_Person4Features.cs` و`.Designer.cs` (واتحدّث `WaseetDbContextModelSnapshot.cs` لوحده)

---

## 2. الملفات اللي اتدمجت

### (ب) الفريق ما لمسهاش ← اتاخدت نسختي
| الملف | اتأكدت إزاي |
|---|---|
| `Views/Shared/_AccountHeader.cshtml` | الفرق سطر الجرس بس |
| `Views/Shared/_AdminHeader.cshtml` | الفرق سطر الجرس بس |
| `Views/Account/Login.cshtml` | الفرق لينك «نسيت كلمة المرور» بس (واتعدّل تاني في القسم 5) |
| `wwwroot/css/pages/auth.css` | الفرق `.a-forgot` بس |
| `wwwroot/css/pages/details.css` | الفرق `.d-map` و`.d-inquiry` بس |
| `DAL/Entities/Inquiry.cs` | الفرق `PropertyId` و`Property` بس |
| `DAL/Entities/User.cs` | الفرق `PhoneVerifiedAt` و`Notifications` بس |
| `DAL/Configurations/InquiryConfiguration.cs` | الفرق علاقة `Property` والـ Index بس (+ مسافة في آخر سطر) |
| `BLL/ViewModels/UserViewModel/VerifyPhoneViewModel.cs` | نسخة الفريق هي الأصلية، و`grep` بيقول **محدش بيستخدم الكلاس** |

### (ج) الاتنين عدّلوها ← نسخة الفريق + تعديلاتي
| الملف | اللي اتعمل |
|---|---|
| `WaseetProject/Program.cs` | الـ 10 سطور بتوعي اتضافوا بعد `IOfficeAccessService` (آخر سطر في بلوك الـ Services). **ما رجّعتش** `IPropertyService` ولا `IFavoriteService` ولا `IPropertyImageStorage`. |
| `DAL/Contexts/WaseetDbContext.cs` | اتضاف `Notifications` و`PasswordResetTokens` و`PhoneVerificationCodes` تحت `PropertyAssignments` (+ تصليح `OnConfiguring`، القسم 4) |
| `DAL/Entities/Property.cs` | `Inquiries` اتضافت تحت `Assignments` بتاعة الفريق |
| `BLL/Services/Classes/UserService.cs` | في `UpdateProfileAsync`: لو الرقم اتغير ← `PhoneVerifiedAt = null`. **تعديل `GetAdvertiserProfileAsync` بتاع الفريق (DisplayName وLogoUrl) زي ما هو.** |
| `Security/SiteRoutes.cs` | `"inquiries" / "الرسائل"` تحت `"add"` في قايمة الناشرين (مالك وسمسار ومكتب). قايمة الموظف (بترجع بدري) **من غير** الرسائل. `MyProperties = "/Owner"` زي ما هي. |
| `Views/Property/Details.cshtml` | متغيرات الخريطة تحت `hasCoords`، ومتغيرات `isSignedIn` و`isOwnListing` و`canMessage` و`draft`، والخريطة مكان `d-location-unavailable`، وفورم `d-inquiry` فوق `d-safety`. **تعديل اللوجو (`LogoUrl`) بتاع الفريق موجود.** بعد الدمج، الفرق الوحيد بينه وبين نسختي هو بلوك اللوجو. |

---

## 3. تعارضات واتحلت إزاي
- **`Program.cs`:** نسختي فيها `IPropertyService` و`IFavoriteService` و`IPropertyImageStorage` (الفريق شالهم). اتاخدت نسخة الفريق وضفت سطوري بس.
- **`SiteRoutes.cs`:** نسختي فيها `MyProperties = "/MyProperties"`، والفريق غيّرها لـ `/Owner`. **اتاخد `/Owner`.**
- **`UserService.cs`:** نسختي فيها `FullName = user.FullName` القديم. **اتاخد تعديل الفريق** (`DisplayNameOf` و`OfficeLogoOf`).
- **`WaseetDbContext.cs`:** نسختي فيها `OnConfiguring` متعلّق ومفيهاش `PropertyAssignments`. اتاخدت نسخة الفريق + DbSets بتوعي + تعليق `OnConfiguring`.
- **`Details.cshtml`:** نسختي مفيهاش اللوجو. اتاخدت نسخة الفريق وضفت أجزائي الـ 4.
- مكانش فيه تعارض في أي ملف تاني.

---

## 4. تصليحات في كود الفريق (القسم 5)

### 🔴 1. `Controllers/reviewpropController.cs`: من غير `[Authorize]`
**قبل:**
```csharp
using Microsoft.AspNetCore.Mvc;
...
namespace WaseetProject.PL.Controllers
{
    public class reviewpropController : Controller
    ...
        public async Task<IActionResult> approveorder(int id)
```
**بعد:**
```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
...
using WaseetProject.Security;

namespace WaseetProject.PL.Controllers
{
    // مراجعة الإعلانات: للأدمن بس
    [Authorize(Policy = Policies.AdminOnly)]
    public class reviewpropController : Controller
    ...
        [HttpPost]
        public async Task<IActionResult> approveorder(int id)
```
- `UpdateStatus` كانت `[HttpPost]` أصلًا. `Index` و`propview` قراية بس (GET).
- **منطق الموافقة ما اتغيرش.**

**`Views/reviewprop/propview.cshtml`، قبل:**
```js
approveBtn.addEventListener("click", () => { ...
    window.location.href = approveUrlTemplate.replace("__ID__", encodeURIComponent(id));
});
rejectBtn.addEventListener("click", () => { ...
    window.location.href = approveUrlTemplate.replace("__ID__", encodeURIComponent(id));
});
```
**بعد:** اتضاف فورم مخفي فيه الـ token، والزرارين بيعملوا POST:
```cshtml
<form id="approveForm" method="post" style="display:none">
    @Html.AntiForgeryToken()
</form>
```
```js
const approveForm = document.getElementById("approveForm");
function postApprove(id) {
    approveForm.action = approveUrlTemplate.replace("__ID__", encodeURIComponent(id));
    approveForm.submit();
}
approveBtn.addEventListener("click", () => { ... postApprove(id); });
// ⚠️ ملاحظة دمج: زرار الرفض بيندَه approveorder (زي نسخة الفريق بالظبط). المنطق ما اتغيرش، محتاج قرار.
rejectBtn.addEventListener("click", () => { ... postApprove(id); });
```

### 🔴 2. `WaseetDbContext.OnConfiguring` بـ connection string ثابت
**قبل:**
```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=WaseetProject;Trusted_Connection=True;TrustServerCertificate=True");
}
```
**بعد:**
```csharp
// الـ connection string بيتقري من "DefaultConnection" في Program.cs (appsettings) بس.
// متفعّلش OnConfiguring بقيمة ثابتة: هيتجاهل الإعدادات والموقع هيقع على الاستضافة.
//protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//{
//    optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;...");
//}
```
✅ أدوات EF شغالة بعد التصليح: الـ Migration اتعملت بـ `--startup-project WaseetProject` وخدت الإعدادات من `Program.cs`.

### 🟠 3. `Views/Shared/_PublicLayout.cshtml`: جرس بين `</head>` و`<body>`
**قبل:**
```cshtml
</head>
<a class="w-notif-btn"
   data-nav-key="notifications"
   aria-label="الإشعارات"
   title="الإشعارات"
   asp-page="/Admin/Notifications">
    <svg ...>...</svg>
</a>
<body data-shell="public">
```
**بعد:**
```cshtml
</head>
<body data-shell="public">
```
- **اتمسح** `WaseetProject.BLL/ViewModels/DashboardViewModel/notifications.cs` (كلاس `Notifications` فيه `id` و`Maseges`). `grep` بيقول محدش بيستخدمه. (فيه نسخة احتياطية منه في الـ scratchpad، والأصل لسه في `team`.)
- ستايلات `.w-notif-btn` في `components.css` و`razor.css` **سبتها** (CSS بتاع الفريق، ومبيأثرش).

### 🟡 4. `appsettings.json`: اسم الداتابيز `WaseetProject1`
**سبته زي ما هو.** الإضافة الوحيدة فيه `"Email": { "Enabled": false }`.

### 🟡 5. `wwwroot/uploads/`
كان موجود في `.gitignore` أصلًا (`WaseetProject/wwwroot/uploads/`)، فمعملتش حاجة. الصور ما اتمسحتش.

---

## 5. تجهيزات الرفع (MonsterASP.NET)
| الحاجة | اللي اتعمل |
|---|---|
| أسرار في الكود | مفيش. `appsettings.json` فيه قيم التطوير بس (`Server=.`، Trusted). |
| `appsettings.Production.example.json` | اتعمل بالأماكن الفاضية، و**مش بيترفع** مع الـ Publish (`CopyToPublishDirectory="Never"`). |
| `.gitignore` | اتضاف `WaseetProject/appsettings.Production.json`. |
| الأدمن | `DbSeeder.BootstrapAdminAsync` بيعمل الأدمن من `Admin:Email` و`Admin:Password` لو مفيش أدمن، والباسورد لازم ≥ 10 (غير كده بيكتب Error ومبيعملش الحساب). ✅ |
| الـ Migrations | `DbSeeder.SeedAsync` بيبدأ بـ `db.Database.MigrateAsync()`. ✅ ولو فشل، `Program.cs` بيكتب Error والموقع بيكمّل (فلازم تبص في الـ Logs). |
| نسيت كلمة المرور | `EmailSettings.PasswordResetAvailable` = Development **أو** `Email:Enabled=true`. لو مش متاحة: اللينك مستخبّي من `Login.cshtml`، و`PasswordController.Forgot` (GET وPOST) بيعرض «الخدمة غير متاحة حاليًا، تواصل مع الإدارة» **من غير ما يعمل token**. اللينك عمره ما بيظهر على الشاشة. في Development زي ما هو. |
| الصور | `FolderImageStorage` بيعمل `Directory.CreateDirectory` قبل الحفظ. ✅ والصور المحلية (`wwwroot/uploads/**`) **مستثناة من الـ Publish** عشان صور التجارب متترفعش. |
| الدليل | `DEPLOY_MONSTERASP.md` |

**لازم تعمله إنت بإيدك:**
1. تعمل `appsettings.Production.json` من القالب وتملاه (الـ connection string من لوحة MonsterASP، وإيميل الأدمن وباسورد ≥ 10).
2. الحساب والموقع والداتابيز وملف الـ Publish Profile من اللوحة.
3. **متعلّمش** على «Remove additional files at destination» وإنت بتعمل Publish.

---

## 6. نتيجة الـ Build والـ Publish والـ Migration
- `dotnet build WaseetProject.slnx` ← **0 Errors** (الـ Warnings: `NU1900` بسبب إن الجهاز مش واصل لـ nuget.org، + Warnings قديمة في كود المشروع).
- `dotnet publish WaseetProject/WaseetProject.PL.csproj -c Release` ← **نجح**. الناتج فيه `web.config` و`appsettings.json`، ومفيهوش القالب ولا `uploads`.
- **الـ Migration:** `20261204141747_Person4Features` (بعد `20261202210000_OfficeEmployees`).
  - `dotnet ef` مش متسطب على الجهاز ومفيش نت، فشغّلت `ef.dll` نسخة **9.0.0** من كاش NuGet (`microsoft.entityframeworkcore.tools/9.0.0`) بنفس الأوامر اللي `Add-Migration` بيستخدمها.

**محتوى `Up`:**
| العملية | التفاصيل |
|---|---|
| `DropIndex` | `IX_Inquiries_ReceiverId` (اتشال عشان اتعمل مكانه `(ReceiverId, Status)` اللي بيغطيه) |
| `AddColumn` | `Users.PhoneVerifiedAt` datetime2 NULL |
| `AddColumn` | `Inquiries.PropertyId` int **NOT NULL** (default 0) |
| `CreateTable` | `Notifications` (FK → Users, Cascade) |
| `CreateTable` | `PasswordResetTokens` (FK → Users, Cascade) |
| `CreateTable` | `PhoneVerificationCodes` (FK → Users, Cascade) |
| `CreateIndex` | `IX_Inquiries_PropertyId`، `IX_Inquiries_ReceiverId_Status`، `IX_Notifications_UserId_IsRead`، `IX_PasswordResetTokens_TokenHash` (Unique)، `IX_PasswordResetTokens_UserId_CreatedAt`، `IX_PhoneVerificationCodes_UserId_CreatedAt` |
| `AddForeignKey` | `FK_Inquiries_Properties_PropertyId` (Cascade) |

✅ **مفيش أي حاجة عن `PropertyAssignments`** ولا أي جدول تاني.

⚠️ **`Inquiries.PropertyId` NOT NULL:** لو جدول `Inquiries` فيه صفوف، هتاخد `PropertyId = 0` والـ FK هيفشل. كود الفريق **مش بيكتب أي Inquiry** (`DbSeeder` بيمسح رسايل الـ demo بس)، فالجدول غالبًا فاضي. على الداتابيز المحلية اتأكد بـ `SELECT COUNT(*) FROM Inquiries;` قبل `database update`. على MonsterASP الداتابيز جديدة، فمفيش مشكلة.

**`database update` ما اتشغّلش.**

---

## 7. خطوات تجربة سريعة (محليًا، Development)
1. `database update` (بعد موافقتك) وبعدين شغّل الموقع.

**🔔 الإشعارات**
- سجّل بحسابين: «أ» مالك عنده عقار منشور، و«ب» أي حساب تاني.
- من «ب» ابعت رسالة على عقار «أ».
- من «أ»: الجرس في الهيدر عليه `1` ← دوس عليه ← `/Notifications` ← «عرض» بيوديك للرسائل ← «تعليم الكل كمقروء» يصفّر العداد.

**🗺️ الخريطة**
- افتح `/Property/Details/{id}` ← قسم «موقع العقار» فيه خريطة OpenStreetMap. المنطقة من غير إحداثيات ← بتعرض وسط مدينة السادات + «موقع المدينة التقريبي».

**✉️ الرسائل**
- «ب» يبعت رسالة (5–1000 حرف) ← رسالة نجاح.
- «أ» على عقاره: **مفيش** فورم. ومن غير تسجيل دخول: «سجّل دخولك عشان تبعت رسالة».
- «أ» ← لينك «الرسائل» في السايدبار ← `/Inquiries` فيها الرسالة وبيانات «ب» والعقار والتابات.
- حساب موظف: **مفيش** لينك «الرسائل» في السايدبار.

**🔑 نسيت كلمة المرور**
- Development: لينك «نسيت كلمة المرور؟» ظاهر ← اكتب إيميل ← افتح نافذة **Output** ← خد اللينك ← باسورد جديد ← ادخل بيه. نفس اللينك تاني ← «اللينك غير صالح».
- Production (`ASPNETCORE_ENVIRONMENT=Production` و`Email:Enabled=false`): اللينك مستخبّي، و`/Password/Forgot` بيقول «الخدمة غير متاحة حاليًا».

**🛡️ تصليح المراجعة**
- من غير دخول أو بحساب مش أدمن: `/reviewprop/propview` ← تحويل للدخول / Access Denied.
- الأدمن: «قبول ونشر» بيشتغل (POST).

---

## 8. تصليحات بعد موافقتك

### زرار «رفض الإعلان» كان بيوافق
- **قبل:** `rejectBtn` بيندَه `approveorder`، فالرفض كان بيخلّي الإعلان `Available`.
- **بعد:**
  - `reviewpropController` فيه action جديدة **`rejectorder`** (`[HttpPost]` وتحت `AdminOnly`). بتحط `Status = Rejected` و`IsFeatured = false`، وبترفض الإعلان المباع أو المؤجر أو المنتهي (نفس قواعد `AdminPropertyService.ChangeStatusAsync`).
  - `propview.cshtml`: زرار الرفض بيبعت POST لـ `rejectorder` (بنفس الفورم المخفي اللي فيه الـ token)، وقبلها بيسأل «متأكد إنك عايز ترفض الإعلان ده؟».
  - `approveorder` **منطقها زي ما هو**.

### إشعارات الموافقة والرفض 🔔
| المكان | الإشعار |
|---|---|
| `reviewpropController.approveorder` | `ListingApproved` «تمت الموافقة على إعلانك»، `TargetUrl = SiteRoutes.MyProperties` (`/Owner`) |
| `reviewpropController.rejectorder` | `ListingRejected` «تم رفض إعلانك»، `TargetUrl = /Owner` |
| `AdminPropertyService.ChangeStatusAsync` | نفس الاتنين، لما **الحالة** تتغير بس (مش لما التمييز بس يتغير). `TargetUrl = "/Owner"` مكتوبة كـ const، لأن الـ BLL مش شايف `SiteRoutes`. |

- الإشعار بيتبعت **مرة واحدة**: لو الإعلان كان مقبول أصلًا ووافقت عليه تاني، مفيش إشعار جديد.
- ⚠️ `AdminPropertyService` **مش متندهة من أي Controller** لسه، فالإشعارات اللي فيها هتشتغل لما الفريق يربطها بصفحة أدمن.
- ✅ `dotnet build` ← **0 Errors**.

**تجربة:** الأدمن يرفض إعلان من `/reviewprop/propview` ← الحالة تبقى «مرفوض» ← صاحب الإعلان يلاقي 🔔 «تم رفض إعلانك»، ولما يدوس عليه يروح على `/Owner`. وبعدين وافق على الإعلان ← 🔔 «تمت الموافقة على إعلانك».

## 9. لسه محتاج قرار منك
1. `UpdateStatus` في نفس الصفحة: الـ JS (`updateStatus`) **مش مستخدم**، ولو اتستخدم هيفشل (مفيش antiforgery token في الـ `fetch`، والقيمة `"Approved"` مش موجودة في `PropertyStatus`). ممكن نمسحها أو نصلّحها.
2. `approveorder` بتنشر أي إعلان حتى لو حالته مباع أو مؤجر (منطق الفريق، ما اتغيرش).
3. إحداثيات المناطق في `DbSeeder.cs` لسه فاضية (الخريطة بتعرض المدينة كلها).
