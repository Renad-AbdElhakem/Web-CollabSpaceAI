namespace CollabSpaceAI.Domain.Entities.Projects
{
    public class ProjectTeam 
    {
        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public int TeamId { get; set; }
        public Team Team { get; set; } = null!;
    }
}
