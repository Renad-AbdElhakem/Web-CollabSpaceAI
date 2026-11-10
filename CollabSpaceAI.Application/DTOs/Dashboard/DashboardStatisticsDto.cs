
namespace CollabSpaceAI.Application.DTOs.Dashboard
{
    public class DashboardStatisticsDto
    {
        public int TotalProjects { get; set; }

        public int TotalTasks { get; set; }

        public int PendingTasks { get; set; }

        public int InProgressTasks { get; set; }

        public int InReviewTasks { get; set; }

        public int CompletedTasks { get; set; }

        public int OverdueTasks { get; set; }

        public double CompletionRate { get; set; }
    }
}
