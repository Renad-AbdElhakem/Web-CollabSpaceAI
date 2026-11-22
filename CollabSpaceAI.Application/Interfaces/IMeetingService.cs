using CollabSpaceAI.Application.DTOs.Meetings;
using CollabSpaceAI.Domain.Enums;

namespace CollabSpaceAI.Application.Interfaces
{
    public interface IMeetingService
    {
        Task<int> CreateMeetingAsync(CreateMeetingDto dto, string currentUserId);
        Task<bool> InviteParticipantsAsync(int meetingId, InviteMeetingParticipantsDto dto, string currentUserId);
        Task CancelMeetingAsync(int meetingId, string currentUserId);
        Task RescheduleMeetingAsync(int meetingId, RescheduleMeetingDto dto, string currentUserId);
        Task UpdateMeetingStatusAsync(int meetingId,MeetingStatus status, string currentUserId);
        Task<MeetingResponseDto?> GetMeetingByIdAsync(int meetingId,string currentUserId);

        Task<IEnumerable<MeetingResponseDto>> GetProjectMeetingsAsync(int projectId,string currentUserId);
    
    }
}