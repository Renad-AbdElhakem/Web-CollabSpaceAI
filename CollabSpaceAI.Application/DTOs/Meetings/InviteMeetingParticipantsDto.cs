using System.ComponentModel.DataAnnotations;

namespace CollabSpaceAI.Application.DTOs.Meetings
{
    public class InviteMeetingParticipantsDto
    {
        [Required(ErrorMessage = "User IDs are required.")]
        [MinLength(1, ErrorMessage = "At least one user must be selected.")]
        public List<string> UserIds { get; set; } = new();
    }
}
