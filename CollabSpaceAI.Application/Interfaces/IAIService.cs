using CollabSpaceAI.Application.DTOs.Meetings;

namespace CollabSpaceAI.Application.Interfaces
{
    public interface IAIService
    {
        Task<MeetingSummaryResponseDto> GenerateMeetingSummaryAsync(string notes);
    }
}