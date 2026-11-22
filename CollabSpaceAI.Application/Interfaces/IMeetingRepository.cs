using CollabSpaceAI.Domain.Entities.Meetings;

namespace CollabSpaceAI.Application.Interfaces
{
    public interface IMeetingRepository
    {
        Task AddAsync(Meeting meeting);
        Task<Meeting?> GetByIdAsync(int meetingId);
        Task AddParticipantsAsync(List<MeetingParticipant> participants);
        Task<List<string>> GetExistingParticipantUserIdsAsync(int meetingId);
        Task AddMeetingSummaryAsync(MeetingSummary meetingSummary);
        Task<MeetingSummary?> GetSummaryByMeetingIdAsync(int meetingId);


    }
}