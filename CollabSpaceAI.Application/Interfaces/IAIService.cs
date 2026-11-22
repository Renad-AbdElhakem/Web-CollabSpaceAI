using CollabSpaceAI.Application.DTOs.Meetings;

namespace CollabSpaceAI.Application.Interfaces
{
    public interface IAIService
    {
        Task<MeetingSummaryResponseDto> GenerateMeetingSummaryAsync(string notes);

        Task<string> AskProjectQuestionAsync(string question, string projectContext);

    }
}