
namespace CollabSpaceAI.Application.DTOs.AI
{
    public class AskAIResponseDto
    {
        public int ProjectId { get; set; }

        public string Question { get; set; } = string.Empty;

        public string Answer { get; set; } = string.Empty;
    }
}
