namespace CollabSpaceAI.Domain.Entities.Projects
{
    public class Project : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public ProjectStatus Status { get; set; }
        public ProjectPriority Priority { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime Deadline { get; set; }

        public Guid ProjectManagerId { get; set; }
        public ApplicationUser ProjectManager { get; set; } = null!;

        public ICollection<TaskItem> TaskItems { get; set; } = new List<TaskItem>();
        public ICollection<ProjectTeam> ProjectTeams { get; set; } = new List<ProjectTeam>();
        public ICollection<Meeting> Meetings { get; set; } = new List<Meeting>();
        public ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();
        public ICollection<ProjectFile> Files { get; set; } = new List<ProjectFile>();
    }
}
