namespace WaseetProject.BLL.Common
{
    public sealed class PropertyScope
    {
        public int PublisherId { get; init; }

        public int? AssignedAgentId { get; init; }

        public bool IsEmployee { get; init; }

        public string? OfficeName { get; init; }

        public bool CanView { get; init; }
        public bool CanAdd { get; init; }
        public bool CanEdit { get; init; }
        public bool CanDelete { get; init; }
    }
}