namespace CollabSpaceAI.Domain.Entities.Meetings
{
    public class MeetingSummary 
    {
        public int Id { get; set; }
        public string Summary { get; set; } = null!;
        public string? Decisions { get; set; }
        public string? NextSteps { get; set; }
        public string? Risks { get; set; }
        public string? ActionItems { get; set; }
        public DateTime CreateAt { get; set; }= DateTime.UtcNow;
        public int MeetingId { get; set; }
        public Meeting Meeting { get; set; } = null!;
    }

}
