
using System.ComponentModel.DataAnnotations;

namespace CollabSpaceAI.Application.DTOs.Meetings
{
    public class RescheduleMeetingDto
    {
        [Required(ErrorMessage = "Meeting date is required.")]
        public DateOnly Date { get; set; }

        [Required(ErrorMessage = "Start time is required.")]
        public TimeOnly StartTime { get; set; }

        [Required(ErrorMessage = "End time is required.")]
        public TimeOnly EndTime { get; set; }
    }
}
