using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.DAL.Entities
{
    public class BrokerProfile: BaseEntity
    {
        [MaxLength(20)]
        public string? Whatsapp { get; set; }

        [MaxLength(1000)]
        public string? Bio { get; set; }

        public bool IsApproved { get; set; }

        // [المكاتب والموظفين] الحقلين دول خاصين بحساب الموظف (agent). باقي الأدوار بتسيبهم على قيمهم الافتراضية.
        // صلاحيات الموظف جوه المكتب
        public EmployeePermissions Permissions { get; set; }
        // عضوية الموظف في المكتب. المكتب بيوقفها من عنده من غير ما يلمس User.IsActive بتاع الإدارة.
        public bool IsMembershipActive { get; set; } = true;
        public User User { get; set; }
        public int UserId {  get; set; }
        // السمسار المستقل ملوش مكتب => CompanyId = null. حساب المكتب بيتربط بالمكتب بتاعه.
        public Company? Company { get; set; }
        public int? CompanyId { get; set; }
    }
}
