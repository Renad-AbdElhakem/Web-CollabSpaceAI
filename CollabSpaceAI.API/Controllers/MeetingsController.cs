using CollabSpaceAI.Application.DTOs.Meetings;
using CollabSpaceAI.Application.Interfaces;
using CollabSpaceAI.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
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
        public async Task<IActionResult> CreateMeeting(
            [FromBody] CreateMeetingDto dto)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized("User is not authenticated.");
            }

            int meetingId = await _meetingService.CreateMeetingAsync(dto, currentUserId);

            return StatusCode(
                StatusCodes.Status201Created,
                new
                {
                    Id = meetingId,
                    Message = "Meeting scheduled successfully."
                });
        }


        [HttpPost("{meetingId}/participants")]
        public async Task<IActionResult> InviteMeetingParticipants(int meetingId,[FromBody] InviteMeetingParticipantsDto dto)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized("User is not authenticated.");
            }

            bool participantsAdded = await _meetingService.InviteParticipantsAsync(meetingId, dto, currentUserId);

            if (!participantsAdded)
            {
                return Ok("All selected users are already participants.");
            }

            return Ok("Participants added successfully.");
        }


        [HttpPatch("{meetingId}/cancel")]
        public async Task<IActionResult> CancelMeeting(int meetingId)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized("User is not authenticated.");
            }

            await _meetingService.CancelMeetingAsync(meetingId, currentUserId);

            return Ok("Meeting cancelled successfully.");
        }


        [HttpPatch("{meetingId}/reschedule")]
        public async Task<IActionResult> RescheduleMeeting(int meetingId,[FromBody] RescheduleMeetingDto dto)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized("User is not authenticated.");
            }

            await _meetingService.RescheduleMeetingAsync(meetingId, dto, currentUserId);

            return Ok("Meeting rescheduled successfully.");
        }

        [HttpPatch("{meetingId}/status")]
        public async Task<IActionResult> UpdateMeetingStatus(int meetingId, [FromQuery] MeetingStatus status)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId)) return Unauthorized("User is not authenticated.");
            await _meetingService.UpdateMeetingStatusAsync(meetingId, status, currentUserId);
            return Ok(new { message = $"Meeting status updated to {status}." });
        }



        [HttpGet("{meetingId}")]
        public async Task<IActionResult> GetMeetingById(int meetingId)
        {
            var currentUserId =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(currentUserId))
                return Unauthorized();

            var meeting = await _meetingService
                .GetMeetingByIdAsync(meetingId, currentUserId);

            if (meeting == null)
                return NotFound("Meeting not found.");

            return Ok(meeting);
        }

        [HttpGet("project/{projectId}")]
        public async Task<IActionResult> GetProjectMeetings(int projectId)
        {
            var currentUserId =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(currentUserId))
                return Unauthorized();

            var meetings = await _meetingService
                .GetProjectMeetingsAsync(projectId, currentUserId);

            return Ok(meetings);
        }

    }
}
