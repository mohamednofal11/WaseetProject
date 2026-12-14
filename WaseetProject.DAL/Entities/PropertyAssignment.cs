namespace WaseetProject.DAL.Entities
{
    public class PropertyAssignment : BaseEntity
    {
        public int PropertyId { get; set; }
        public Property Property { get; set; } = null!;

        public int AgentUserId { get; set; }
        public User AgentUser { get; set; } = null!;

        public int AssignedByUserId { get; set; }
        public User AssignedByUser { get; set; } = null!;

        public DateTime AssignedAt { get; set; } = DateTime.Now;
        public DateTime? EndedAt { get; set; }
    }
}
