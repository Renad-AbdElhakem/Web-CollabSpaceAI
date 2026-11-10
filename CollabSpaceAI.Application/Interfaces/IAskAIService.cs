
using CollabSpaceAI.Application.DTOs.AI;

namespace CollabSpaceAI.Application.Interfaces
{
    public interface IAskAIService
    {
        Task<AskAIResponseDto> AskAsync(AskAIRequestDto dto,string currentUserId);
    }
}
