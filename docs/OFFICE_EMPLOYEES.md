# المكاتب والموظفين (الشخص 3)

## قرار نموذج الملكية
- **صاحب المكتب** = حساب بدور `agency` الـ `BrokerProfile` بتاعه عليه `CompanyId` = المكتب. (ده نفس الحل المؤقت اللي كان شغال، اتثبّت رسمي. مفيش عمود `OwnerUserId` جديد.)
- **الموظف** = حساب بدور `agent` والـ `BrokerProfile` بتاعه على **نفس** `CompanyId`.
- الموظف مش ناشر مستقل: أي عقار بيضيفه بيتسجّل `Property.UserId = صاحب المكتب` (فبيظهر في الموقع باسم المكتب)، ويتسجّل له إسناد في جدول `PropertyAssignments` (الموظف = المسؤول).
- كل عمليات المكتب (`EmployeeService`) بتتفلتر بـ `CompanyId` بتاع حساب المكتب الحالي، فمكتب مينفعش يشوف/يعدّل موظف مكتب تاني.

## الصلاحيات (`EmployeePermissions`، بتتخزن كرقم في `BrokerProfiles.Permissions`)
| الصلاحية | المعنى |
|---|---|
| عرض (View) | يشوف العقارات المسندة له |
| إضافة (Add) | يضيف عقار باسم المكتب (بيتسند له تلقائي) |
| تعديل (Edit) | يعدّل العقارات المسندة له (والتعديل بيرجّع الإعلان Pending زي أي ناشر) |
| إدارة (Manage) | كل عقارات المكتب: عرض / إضافة / تعديل / حذف. الإسناد وإدارة الموظفين وبيانات المكتب لحساب المكتب بس |

- `Manage` بيشمل الباقي، وأي إضافة/تعديل معاهم عرض تلقائي (`Normalize()`).
- من غير أي صلاحية (None): الموظف مش بيشوف عقارات، وإسناداته بترجع للمكتب.
- الحذف للمكتب أو للموظف اللي معاه Manage بس.

## الإيقاف
- `BrokerProfiles.IsMembershipActive`: المكتب هو اللي بيوقف/يفعّل **عضوية** الموظف. ده منفصل عن `Users.IsActive` اللي الإدارة بتتحكم فيه (المكتب مينفعش يرجّع موظف الإدارة موقوفه).
- إيقاف الموظف بيرجّع كل عقاراته المسندة للمكتب.
- الموظف الموقوف لسه ممكن يدخل على حسابه، لكن لوحة العقارات بتوديه لصفحة حسابه برسالة بالسبب.

## تغييرات الداتابيز (Migration: `20261202210000_OfficeEmployees`)
- `BrokerProfiles.Permissions int NOT NULL DEFAULT 0`
- `BrokerProfiles.IsMembershipActive bit NOT NULL DEFAULT 1`
- جدول جديد `PropertyAssignments` (سجل الإسناد بالتاريخ): `PropertyId`, `AgentUserId`, `AssignedByUserId`, `AssignedAt`, `EndedAt`.
  - التكليف الحالي = `EndedAt IS NULL`، وفيه واحد بس لكل عقار (unique index مفلتر).
  - إعادة الإسناد بتقفل القديم (`EndedAt`) وتفتح جديد، فالتاريخ بيفضل محفوظ.
  - مسح العقار بيمسح سجله (Cascade)، والمستخدمين Restrict.

> الـ Migration والـ Snapshot اتكتبوا يدوي (مفيش .NET SDK وقت التنفيذ). قبل ما تدمجه شغّل:
> `dotnet ef migrations has-pending-model-changes --project WaseetProject.DAL --startup-project WaseetProject`
> لو رجّع إن فيه تغييرات: امسح ملفي `20261202210000_OfficeEmployees*` ورجّع الـ Snapshot، وبعدها `dotnet ef migrations add OfficeEmployees`. (EF 9 بيرفض `Migrate()` لو الـ Snapshot مش مطابق للموديل.)

## الصفحات
| المسار | الوظيفة |
|---|---|
| `/Company/Edit` | بيانات المكتب + رفع/مسح اللوجو (`SaveMyCompanyAsync` + `LogoStorage`) |
| `/Employees` | قائمة الموظفين + بحث + إيقاف/تفعيل |
| `/Employees/Create` | إنشاء حساب موظف (من غير إيميل: المكتب بيحط كلمة مرور مؤقتة) |
| `/Employees/Permissions/{id}` | تعديل صلاحيات موظف |
| `/Employees/Assignments` | إسناد / إعادة إسناد / إرجاع عقار للمكتب (فلتر بالموظف أو غير المسند) |
| `/Dashboard` و `/Owner` | بقوا بيشتغلوا للموظف على نطاقه وصلاحياته (`OfficeAccessService`) |

## الملفات
**جديدة:** `CompanyController`, `EmployeesController`, `Models/EmployeeLabels`, `Views/Company/Edit`, `Views/Employees/*`,
`EmployeeService` + `IEmployeeService`, `OfficeAccessService` + `IOfficeAccessService`, `PropertyScope`, `EmployeeViewModels`,
`EmployeePermissions`, `PropertyAssignmentConfiguration`, الـ Migration (ملفين).

**اتعدّلت (إضافات صغيرة، السلوك القديم زي ما هو):**
`RoleNames` (+`CanManageListings`), `Policies` (+`ListingsAccess`), `SiteRoutes` (+روابط وقايمة المكتب والموظف), `RoleHome` (الموظف → `/Dashboard`),
`Program.cs` (تسجيل خدمتين), `BrokerProfile` و`Property` (+حقول), `OwnerService`/`IOwnerService` (+باراميتر اختياري `assignedAgentId`),
`OwnerController` و`DashboardController` (النطاق والصلاحيات), و`Owner/Index` و`Dashboard/Index` و`_MyPropertiesTable` (إخفاء أزرار مش مسموحة), والـ Snapshot.

## اختبار يدوي مقترح
1. سجّل حساب مكتب → `/Company/Edit` احفظ البيانات وارفع لوجو.
2. `/Employees/Create` أضف موظف بصلاحية عرض فقط → سجّل دخول بيه: `/Dashboard` فاضي وبدون زر إضافة.
3. من `/Employees/Assignments` اسند له عقار → يظهر عنده، وزر تعديل/حذف مخفي.
4. اديله تعديل ثم إدارة وراجع الأزرار، ثم أوقفه وتأكد إن العقار رجع للمكتب.
5. جرّب فتح `/Owner/Edit/{id}` لعقار مش مسند له → 404.
6. أعد إسناد العقار لموظف تاني: الأول مبقاش يشوفه، والسجل القديم في `PropertyAssignments` عليه `EndedAt`.
7. من مكتب تاني جرّب POST على `/Employees/Assign` أو `/Employees/Permissions` بـ id موظف/عقار مش بتوعك → 404/خطأ ومفيش تغيير.
