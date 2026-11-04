namespace CollabSpaceAI.Domain.Entities.Meetings
{
    public class MeetingParticipant 
    {
        public int MeetingId { get; set; }
        public Meeting Meeting { get; set; } = null!;

        public string UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
    }
}
