using CollabSpaceAI.Domain.Enums;

namespace CollabSpaceAI.Application.DTOs.Projects
{
    public class ProjectOverviewDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public ProjectStatus Status { get; set; }
        public ProjectPriority Priority { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime Deadline { get; set; }
        public DateTime CreatedAt { get; set; }
        public double CompletionPercentage { get; set; }

        public ProjectTasksSummaryDto TasksSummary { get; set; } = new();
        public List<ProjectTaskOverviewDto> Tasks { get; set; } = new();
        public List<ProjectTeamOverviewDto> Teams { get; set; } = new();
        public List<ProjectFileOverviewDto> Files { get; set; } = new();
        public List<ProjectMeetingOverviewDto> Meetings { get; set; } = new();
    }

    public class ProjectTasksSummaryDto
    {
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int InProgressTasks { get; set; }
        public int PendingTasks { get; set; }
        public int InReviewTasks { get; set; }
    }

    public class ProjectTaskOverviewDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public Task_Status Status { get; set; }
        public ProjectPriority Priority { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? AssignedToId { get; set; }
        public string? AssignedToName { get; set; }
        public int TeamId { get; set; }
        public string? TeamName { get; set; }
    }

    public class ProjectTeamOverviewDto
    {
        public int TeamId { get; set; }
        public string TeamName { get; set; } = null!;
        public string? Description { get; set; }
        public int MembersCount { get; set; }
    }

    public class ProjectFileOverviewDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Path { get; set; } = null!;
        public long Size { get; set; }
        public string? UploadedById { get; set; }
        public string? UploadedByName { get; set; }
    }

    public class ProjectMeetingOverviewDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public MeetingStatus Status { get; set; }
        public string? MeetingLink { get; set; }
    }
}
