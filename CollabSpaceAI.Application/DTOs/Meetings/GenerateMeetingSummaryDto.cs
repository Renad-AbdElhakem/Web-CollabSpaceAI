using System.ComponentModel.DataAnnotations;

namespace CollabSpaceAI.Application.DTOs.Meetings
{
    public class GenerateMeetingSummaryDto
    {
        [Required(ErrorMessage = "Meeting notes are required.")]
        public string Notes { get; set; } = null!;
    }
}