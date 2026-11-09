using CollabSpaceAI.Application.DTOs.Meetings;

namespace CollabSpaceAI.Application.Interfaces.Meetings.AI
{
    public interface IAIMeetingSummaryService
    {
        Task<MeetingSummaryResponseDto> GenerateSummaryAsync(int meetingId,GenerateMeetingSummaryDto dto,string currentUserId);

    }
}