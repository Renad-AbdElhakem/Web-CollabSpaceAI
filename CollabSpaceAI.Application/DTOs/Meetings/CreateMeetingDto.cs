namespace CollabSpaceAI.Application.DTOs.Meetings
{
    public class CreateMeetingDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }

        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }

        public string? MeetingLink { get; set; }
        public int ProjectId { get; set; }
    }
}
