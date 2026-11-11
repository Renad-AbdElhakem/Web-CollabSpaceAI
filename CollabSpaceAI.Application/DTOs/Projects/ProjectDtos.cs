using CollabSpaceAI.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace CollabSpaceAI.Application.DTOs.Projects
{
    public class CreateProjectDto
    {
        [Required(ErrorMessage = "Project name is required.")]
        [MaxLength(200, ErrorMessage = "Project name cannot exceed 200 characters.")]
        public string Name { get; set; } = null!;

        [MaxLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
        public string? Description { get; set; }

        public ProjectStatus Status { get; set; } = ProjectStatus.Pending;

        public ProjectPriority Priority { get; set; } = ProjectPriority.Medium;

        [Required(ErrorMessage = "Start date is required.")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Deadline is required.")]
        public DateTime Deadline { get; set; }
    }

    public class UpdateProjectDto
    {
        [Required(ErrorMessage = "Project name is required.")]
        [MaxLength(200, ErrorMessage = "Project name cannot exceed 200 characters.")]
        public string Name { get; set; } = null!;

        [MaxLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
        public string? Description { get; set; }

        [Required]
        public ProjectStatus Status { get; set; }

        [Required]
        public ProjectPriority Priority { get; set; }

        [Required(ErrorMessage = "Start date is required.")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Deadline is required.")]
        public DateTime Deadline { get; set; }
    }

    public class ProjectResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public ProjectStatus Status { get; set; }
        public ProjectPriority Priority { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime Deadline { get; set; }
        public DateTime CreatedAt { get; set; }
        public int TeamsCount { get; set; }
        public int TasksCount { get; set; }
        public int FilesCount { get; set; }
    }

    public class ProjectFilterDto
    {
        public string? Search { get; set; }
        public ProjectStatus? Status { get; set; }
        public ProjectPriority? Priority { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class AssignTeamsDto
    {
        [Required(ErrorMessage = "At least one team ID must be provided.")]
        public List<int> TeamIds { get; set; } = new();
    }
}
