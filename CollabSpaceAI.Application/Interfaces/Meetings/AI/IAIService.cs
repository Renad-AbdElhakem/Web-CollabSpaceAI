using CollabSpaceAI.Application.DTOs.Meetings;

namespace CollabSpaceAI.Application.Interfaces.Meetings.AI
{
    public interface IAIService
    {
        Task<MeetingSummaryResponseDto> GenerateMeetingSummaryAsync(string notes);

        Task<string> AskProjectQuestionAsync(string question, string projectContext);

    }
}