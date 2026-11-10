
namespace CollabSpaceAI.Application.DTOs.Reports
{
    public class MemberProductivityDto
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;

        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int InProgressTasks { get; set; }
        public int OverdueTasks { get; set; }

        public double CompletionRate { get; set; }
    }
}
