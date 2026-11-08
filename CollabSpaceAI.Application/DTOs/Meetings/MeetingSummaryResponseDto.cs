namespace CollabSpaceAI.Application.DTOs.Meetings
{
    public class MeetingSummaryResponseDto
    {
        public int Id { get; set; }

        public string Summary { get; set; } = string.Empty;

        public string? Decisions { get; set; }

        public string? NextSteps { get; set; }

        public string? Risks { get; set; }

        public string? ActionItems { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}