using CollabSpaceAI.Application.DTOs.Meetings;

namespace CollabSpaceAI.Application.Interfaces.Services
{
    public interface IMeetingService
    {
        Task<int> CreateMeetingAsync(CreateMeetingDto dto, string currentUserId);
        Task<bool> InviteParticipantsAsync(int meetingId, InviteMeetingParticipantsDto dto, string currentUserId);
        Task CancelMeetingAsync(int meetingId, string currentUserId);
        Task RescheduleMeetingAsync(int meetingId, RescheduleMeetingDto dto, string currentUserId);

    }
}