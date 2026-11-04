
namespace CollabSpaceAI.Domain.Entities.Projects
{
    public class TaskItem : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public Task_Status Status { get; set; }
        public ProjectPriority Priority { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public string AssignedToId { get; set; }
        public ApplicationUser AssignedTo { get; set; } = null!;

        public int TeamId { get; set; }
        public Team Team { get; set; } = null!;

        public ICollection<TaskFile> Files { get; set; } = new List<TaskFile>();
    }
}
