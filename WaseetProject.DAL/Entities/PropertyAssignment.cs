namespace WaseetProject.DAL.Entities
{
    // [المكاتب والموظفين] إسناد عقار لموظف. بنحتفظ بالتاريخ: إعادة الإسناد بتقفل الحالي (EndedAt) وتفتح واحد جديد.
    // التكليف الحالي = EndedAt null، وفيه الأكتر واحد لكل عقار (unique index مفلتر).
    public class PropertyAssignment : BaseEntity
    {
        public int PropertyId { get; set; }
        public Property Property { get; set; } = null!;

        // الموظف المسؤول
        public int AgentUserId { get; set; }
        public User AgentUser { get; set; } = null!;

        // اللي عمل الإسناد (صاحب المكتب، أو الموظف نفسه لو أضاف العقار بنفسه)
        public int AssignedByUserId { get; set; }
        public User AssignedByUser { get; set; } = null!;

        public DateTime AssignedAt { get; set; } = DateTime.Now;
        public DateTime? EndedAt { get; set; }
    }
}
