namespace CollabSpaceAI.Domain.Entities.Meetings
{
    public class MeetingSummary : BaseEntity
    {
        public string Summary { get; set; } = null!;
        public string? Decisions { get; set; }
        public string? NextSteps { get; set; }
        public string? Risks { get; set; }

        public Guid MeetingId { get; set; }
        public Meeting Meeting { get; set; } = null!;
    }

}
