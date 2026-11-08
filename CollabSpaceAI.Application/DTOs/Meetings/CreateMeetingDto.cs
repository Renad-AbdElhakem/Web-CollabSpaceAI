
using System.ComponentModel.DataAnnotations;

namespace CollabSpaceAI.Application.DTOs.Meetings
{
    public class CreateMeetingDto
    {
        [Required(ErrorMessage = "Meeting title is required.")]
        [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string Title { get; set; } = null!;

        [MaxLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string? Description { get; set; }

        [Required]
        public DateOnly Date { get; set; }

        [Required]
        public TimeOnly StartTime { get; set; }

        [Required]
        public TimeOnly EndTime { get; set; }

        [Url(ErrorMessage = "Meeting link must be a valid URL.")]
        [MaxLength(500)]
        public string? MeetingLink { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Project ID must be greater than zero.")]
        public int ProjectId { get; set; }
    }
}
