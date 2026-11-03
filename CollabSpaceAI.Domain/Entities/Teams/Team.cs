namespace CollabSpaceAI.Domain.Entities.Teams
{
    public class Team : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public ICollection<TeamMember> TeamMembers { get; set; } = new List<TeamMember>();
        public ICollection<ProjectTeam> ProjectTeams { get; set; } = new List<ProjectTeam>();
        public ICollection<TaskItem> TaskItems { get; set; } = new List<TaskItem>();
    }
}
