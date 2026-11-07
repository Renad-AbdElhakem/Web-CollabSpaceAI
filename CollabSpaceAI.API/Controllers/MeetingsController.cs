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


        [HttpPost("{meetingId}/participants")]
        public async Task<IActionResult> InviteMeetingParticipants(int meetingId, [FromBody] InviteMeetingParticipantsDto dto)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized("User is not authenticated.");
            }

            try
            {
                bool participantsAdded = await _meetingService.InviteParticipantsAsync(meetingId, dto, currentUserId);

                if (!participantsAdded)
                {
                    return Ok("All selected users are already participants.");
                }

                return Ok("Participants added successfully.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
            }
        }




        [HttpPatch("{meetingId}/cancel")]
        public async Task<IActionResult> CancelMeeting(int meetingId)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized("User is not authenticated.");
            }

            try
            {
                await _meetingService.CancelMeetingAsync(
                    meetingId, currentUserId);

                return Ok("Meeting cancelled successfully.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(
                    StatusCodes.Status403Forbidden,
                    ex.Message);
            }
        }


        [HttpPatch("{meetingId}/reschedule")]
        public async Task<IActionResult> RescheduleMeeting(int meetingId,[FromBody] RescheduleMeetingDto dto)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized("User is not authenticated.");
            }

            try
            {
                await _meetingService.RescheduleMeetingAsync(
                    meetingId, dto, currentUserId);

                return Ok("Meeting rescheduled successfully.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(
                    StatusCodes.Status403Forbidden,
                    ex.Message);
            }
        }
    }
}