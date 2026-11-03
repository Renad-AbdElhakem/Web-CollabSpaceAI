namespace CollabSpaceAI.Domain.Entities.Meetings
{
    public class Meeting : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public MeetingStatus Status { get; set; }
        public string? MeetingLink { get; set; }

        public Guid ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public ICollection<MeetingParticipant> Participants { get; set; } = new List<MeetingParticipant>();
        public ICollection<MeetingSummary> Summaries { get; set; } = new List<MeetingSummary>();
    }
}
