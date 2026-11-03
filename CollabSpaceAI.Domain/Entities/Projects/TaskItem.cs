
namespace CollabSpaceAI.Domain.Entities.Projects
{
    public class TaskItem : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public Task_Status Status { get; set; }

        public Guid ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public Guid AssignedToId { get; set; }
        public ApplicationUser AssignedTo { get; set; } = null!;

        public Guid TeamId { get; set; }
        public Team Team { get; set; } = null!;

        public ICollection<TaskFile> Files { get; set; } = new List<TaskFile>();
    }
}
