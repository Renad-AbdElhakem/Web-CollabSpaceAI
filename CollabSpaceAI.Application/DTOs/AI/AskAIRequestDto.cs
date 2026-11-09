
using System.ComponentModel.DataAnnotations;

namespace CollabSpaceAI.Application.DTOs.AI
{
    public class AskAIRequestDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "A valid project ID is required.")]
        public int ProjectId { get; set; }

        [Required(ErrorMessage = "Question is required.")]
        [MaxLength(2000, ErrorMessage = "Question cannot exceed 2000 characters.")]
        public string Question { get; set; } = string.Empty;
    }
}
