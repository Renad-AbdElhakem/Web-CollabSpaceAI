namespace CollabSpaceAI.Domain.Entities.Meetings
{
    public class Meeting : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public MeetingStatus Status { get; set; } = MeetingStatus.Scheduled;
        public string? MeetingLink { get; set; }
        public string? Notes { get; set; }
        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public string CreatedByUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
    
        public MeetingSummary MeetingSummary { get; set; }
        public ICollection<MeetingParticipant> Participants { get; set; } = new List<MeetingParticipant>();
      
    }
}
