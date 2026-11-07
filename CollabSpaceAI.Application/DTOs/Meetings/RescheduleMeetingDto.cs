namespace CollabSpaceAI.Application.DTOs.Meetings
{
    public class RescheduleMeetingDto
    {
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
    }
}
