
using System.Security.Claims;
using CollabSpaceAI.Application.DTOs.Meetings;
using CollabSpaceAI.Application.Interfaces.Meetings.AI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollabSpaceAI.API.Controllers.AI
{
    [ApiController]
    [Route("api/meetings")]
    [Authorize]
    public class AIMeetingSummaryController : ControllerBase
    {
        private readonly IAIMeetingSummaryService _summaryService;

        public AIMeetingSummaryController(IAIMeetingSummaryService summaryService)
        {
            _summaryService = summaryService;
        }




        [HttpPost("{meetingId}/generate-summary")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GenerateSummary(int meetingId,[FromBody] GenerateMeetingSummaryDto dto)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized("User is not authenticated.");
            }

            var result = await _summaryService.GenerateSummaryAsync(meetingId,dto,currentUserId);

            return Ok(result);
        }
    }
}
