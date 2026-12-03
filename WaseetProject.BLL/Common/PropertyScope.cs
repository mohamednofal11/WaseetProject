namespace WaseetProject.BLL.Common
{
    // [المكاتب والموظفين] نطاق عقارات المستخدم الحالي وإيه المسموح له بيه.
    // الناشر العادي (مالك / سمسار / مكتب): عقاراته هو وكل الصلاحيات.
    // الموظف: عقارات المكتب اللي مسندة له (أو كل عقارات المكتب لو معاه Manage) حسب صلاحياته.
    public sealed class PropertyScope
    {
        // UserId اللي بتتخزن بيه العقارات وبتتفلتر بيه (الناشر نفسه، أو صاحب المكتب لو الموظف)
        public int PublisherId { get; init; }

        // لو متحدد: العقارات المسندة للموظف ده بس
        public int? AssignedAgentId { get; init; }

        public bool IsEmployee { get; init; }

        // اسم المكتب اللي الموظف تابع له (للعرض)
        public string? OfficeName { get; init; }

        public bool CanView { get; init; }
        public bool CanAdd { get; init; }
        public bool CanEdit { get; init; }
        public bool CanDelete { get; init; }
    }
}