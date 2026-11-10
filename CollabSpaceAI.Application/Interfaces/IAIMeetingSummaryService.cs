using CollabSpaceAI.Application.DTOs.Meetings;

namespace CollabSpaceAI.Application.Interfaces
{
    public interface IAIMeetingSummaryService
    {
        Task<MeetingSummaryResponseDto> GenerateSummaryAsync(int meetingId,GenerateMeetingSummaryDto dto,string currentUserId);

    }
}