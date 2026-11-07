using CollabSpaceAI.Application.DTOs.Meetings;

namespace CollabSpaceAI.Application.Interfaces.Services
{
    public interface IMeetingService
    {
        Task<int> CreateMeetingAsync(CreateMeetingDto dto, string currentUserId);
        Task<bool> InviteParticipantsAsync(int meetingId, InviteMeetingParticipantsDto dto, string currentUserId);

    }
}