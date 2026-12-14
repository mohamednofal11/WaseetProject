# رفع «وسيط» على MonsterASP.NET (خطوة بخطوة)

> MonsterASP.NET استضافة ASP.NET مجانية وفيها SQL Server. أسماء الأزرار في اللوحة ممكن تختلف شوية عن المكتوب هنا، بس الخطوات هي هي.

---

## 0. قبل ما تبدأ
- Visual Studio 2022 (آخر تحديث) و.NET 9 SDK.
- المشروع بيعمل Build من غير أخطاء: `dotnet build WaseetProject.slnx`.
- **مفيش أي باسورد في الكود ولا في `appsettings.json`.** الإعدادات الحقيقية هتبقى في `appsettings.Production.json` بس، والملف ده في `.gitignore` (**متعملوش commit أبدًا**).

---

## 1. الحساب والموقع والداتابيز
1. ادخل على موقع MonsterASP.NET واعمل **حساب مجاني** وأكّد الإيميل.
2. من لوحة التحكم: **Websites ← Create website**. اختار اسم (الموقع هياخد دومين فرعي مجاني زي `waseet.runasp.net`).
3. من **Databases ← Create database** اختار **MSSQL**. سجّل عندك:
   - اسم السيرفر (Server)
   - اسم الداتابيز (Database)
   - اسم المستخدم (Login / User)
   - كلمة المرور
4. ⚠️ الاستضافة **مفيهاش Windows Authentication**. لازم **SQL Authentication** (`User Id` و`Password`)، ومينفعش `Trusted_Connection=True`.

---

## 2. ملف `appsettings.Production.json`
1. في فولدر `WaseetProject` انسخ `appsettings.Production.example.json` وسمّي النسخة **`appsettings.Production.json`**.
2. املا الأماكن الفاضية:
   ```json
   {
     "ConnectionStrings": { "DefaultConnection": "Server=<SERVER>;Database=<DB>;User Id=<USER>;Password=<PASSWORD>;TrustServerCertificate=True;MultipleActiveResultSets=True" },
     "Admin": { "Email": "<ADMIN_EMAIL>", "Password": "<ADMIN_PASSWORD_10+_CHARS>", "FullName": "مشرف وسيط" },
     "Email": { "Enabled": false },
     "Logging": { "LogLevel": { "Default": "Warning" } }
   }
   ```
   - `<SERVER>` و`<DB>` و`<USER>` و`<PASSWORD>`: من صفحة الداتابيز في اللوحة (غالبًا فيه زرار بيوريك الـ connection string جاهز، خد منه القيم دي).
   - `Admin:Password`: **10 حروف على الأقل**، وإلا حساب الأدمن مش هيتعمل (هتلاقي `Admin:Password قصير` في الـ Log).
   - `Email:Enabled`: **سيبه `false`** (شوف القسم 6).
3. الملف ده **بيترفع مع الـ Publish** عادي (هو جوه المشروع)، بس **مش بيدخل Git**.

> الاستضافة بتشغّل الموقع بـ `ASPNETCORE_ENVIRONMENT=Production` (الافتراضي)، فالموقع بيقرا `appsettings.json` وبعده `appsettings.Production.json` اللي بيغطّي عليه.

---

## 3. الرفع من Visual Studio
1. من لوحة MonsterASP، صفحة الموقع ← **Deploy / WebDeploy** ← **Download publish profile** (ملف `.publishsettings`). لو WebDeploy مقفول، فعّله الأول من نفس الصفحة.
2. في Visual Studio: كليك يمين على مشروع **WaseetProject** ← **Publish**.
3. **New profile ← Import Profile** ← اختار ملف `.publishsettings`.
4. من **Show all settings / More actions ← Edit**:
   - Configuration: **Release**
   - Target Framework: **net9.0**
   - Deployment mode: **Framework-dependent**
   - ⚠️ **متعلّمش** على «Remove additional files at destination»، عشان متمسحش الصور اللي الناس رفعتها على السيرفر (`wwwroot/uploads`).
5. اضغط **Publish**.

**الـ Migrations:** مش محتاج تشغّل `database update` على السيرفر. `DbSeeder` بيعمل `Database.MigrateAsync()` لوحده أول ما الموقع يشتغل (`WaseetProject/Data/DbSeeder.cs`)، وبعدها بيملا الأدوار والتصنيفات والمناطق، وبيعمل حساب الأدمن لو مفيش أدمن.

**الصور:** بتتحفظ على قرص السيرفر في `wwwroot/uploads/...`، والفولدر بيتعمل لوحده (`Directory.CreateDirectory` في `Storage/FolderImageStorage.cs`). الصور اللي على جهازك **مش بتترفع** (مستثناة في `WaseetProject.PL.csproj`).

---

## 4. لو الموقع وقع (500.30 أو صفحة بيضا)
1. من **File Manager** في اللوحة (أو FTP) افتح `web.config` في فولدر الموقع.
2. غيّر:
   ```xml
   stdoutLogEnabled="false"
   ```
   لـ
   ```xml
   stdoutLogEnabled="true"
   ```
   (`stdoutLogFile=".\logs\stdout"` موجودة أصلًا.) لو فولدر `logs` مش موجود، اعمله.
3. افتح الموقع تاني، وبعدين افتح أحدث ملف في `logs\`.
4. أشهر الأسباب:
   - `فشل تجهيز الداتابيز...` أو `Login failed for user`: الـ connection string غلط.
   - `A network-related or instance-specific error`: اسم السيرفر غلط.
   - `Admin:Password قصير`: الباسورد أقل من 10.
5. ⚠️ **رجّع `stdoutLogEnabled="false"` بعد ما تخلص**، لأن الملفات بتكبر.

---

## 5. Checklist بعد الرفع
- [ ] الصفحة الرئيسية بتفتح، وفيها المناطق والأنواع.
- [ ] **التسجيل**: اعمل حساب مالك جديد.
- [ ] **الدخول** بالحساب ده. (لينك «نسيت كلمة المرور؟» **مش المفروض يظهر** طول ما `Email:Enabled=false`.)
- [ ] **إضافة عقار** برفع صورة، والصورة بتظهر.
- [ ] **دخول الأدمن** بـ `Admin:Email` و`Admin:Password`، وافتح `/reviewprop/propview` ووافق على العقار.
- [ ] العقار بقى ظاهر في `/Property`، وصفحته فيها **الخريطة**.
- [ ] من حساب تاني: ابعت **رسالة** للمعلن من صفحة العقار.
- [ ] المعلن: **الجرس 🔔** عليه رقم، و`/Notifications` و`/Inquiries` فيهم الرسالة.
- [ ] `/Password/Forgot` بيقول «الخدمة غير متاحة حاليًا، تواصل مع الإدارة».

---

## 6. «نسيت كلمة المرور» على السيرفر 🔐
- الإيميل حاليًا **وهمي**: `LogEmailSender` بيكتب الرسالة في الـ Log بس، يعني على السيرفر اللينك مش هيوصل لحد.
- عشان كده طول ما **`Email:Enabled=false`** وإحنا مش في Development:
  - لينك «نسيت كلمة المرور؟» **مستخبّي** من صفحة الدخول.
  - `/Password/Forgot` بيعرض «الخدمة غير متاحة حاليًا، تواصل مع الإدارة»، و**مبيعملش token خالص**.
- ⛔ **متحوّلش `Email:Enabled` لـ `true`** غير لما يتعمل `SmtpEmailSender : IEmailSender` حقيقي ويتسجّل في `Program.cs` مكان `LogEmailSender`. لو فعّلته والإيميل لسه وهمي، اللينكات هتتكتب في الـ Logs.
- لو حد نسي الباسورد دلوقتي: الأدمن يتصرف (مفيش شاشة لده لسه).
