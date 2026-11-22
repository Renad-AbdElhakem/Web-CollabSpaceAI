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

        //Task<Meeting?> GetSummaryMeetingByIdAsync(int meetingId);
        Task<MeetingSummary?> GetSummaryByMeetingIdAsync(int meetingId);

        Task<Meeting?> GetMeetingForUserAsync(int meetingId,string currentUserId,bool isAdmin);

        Task<List<Meeting>> GetProjectMeetingsForUserAsync(int projectId,string currentUserId,bool isAdmin);
    }
}