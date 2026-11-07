using CollabSpaceAI.Application.DTOs.Meetings;
using CollabSpaceAI.Application.Interfaces.Services;
using CollabSpaceAI.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CollabSpaceAI.API.Controllers
{
    [ApiController]
    [Route("api/meetings")]
    [Authorize]
    public class MeetingsController : ControllerBase
    {
        private readonly IMeetingService _meetingService;

        public MeetingsController(IMeetingService meetingService)
        {
            _meetingService = meetingService;
        }



        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CreateMeeting([FromBody] CreateMeetingDto dto)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized("User is not authenticated.");
            }

            try
            {
                int meetingId = await _meetingService.CreateMeetingAsync(
                    dto,
                    currentUserId);

                return StatusCode(
                    StatusCodes.Status201Created,
                    new
                    {
                        Id = meetingId,
                        Message = "Meeting scheduled successfully."
                    });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException)
            {
                return StatusCode(
                    StatusCodes.Status403Forbidden,
                    "You do not have permission to schedule meetings.");
            }
        }


        //[HttpPost]
        //public async Task<IActionResult> CreateMeeting(
        //                            [FromBody] CreateMeetingDto dto,
        //                            CancellationToken cancellationToken)
        //{
        //    var currentUserId = User.FindFirst(
        //        ClaimTypes.NameIdentifier)?.Value;

        //    if (string.IsNullOrEmpty(currentUserId))
        //    {
        //        return Unauthorized("User is not authenticated.");
        //    }

        //    int meetingId = await _meetingService.CreateMeetingAsync(
        //        dto,
        //        currentUserId,
        //        cancellationToken);

        //    return StatusCode(StatusCodes.Status201Created,
        //        new { Id = meetingId, Message = "Meeting scheduled successfully." });
        //}
    }
}