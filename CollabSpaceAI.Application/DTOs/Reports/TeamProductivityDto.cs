
namespace CollabSpaceAI.Application.DTOs.Reports
{
    public class TeamProductivityDto
    {
        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;

        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int InProgressTasks { get; set; }
        public int OverdueTasks { get; set; }

        public double CompletionRate { get; set; }
    }
}
