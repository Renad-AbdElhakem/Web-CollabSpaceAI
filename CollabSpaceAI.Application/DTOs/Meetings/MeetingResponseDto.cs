
using CollabSpaceAI.Domain.Enums;

namespace CollabSpaceAI.Application.DTOs.Meetings
{
    public class MeetingResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public MeetingStatus Status { get; set; }
        public string? MeetingLink { get; set; }
        public string? Notes { get; set; }
        public int ProjectId { get; set; }
        public string CreatedByUserId { get; set; } = string.Empty;
    }
}
