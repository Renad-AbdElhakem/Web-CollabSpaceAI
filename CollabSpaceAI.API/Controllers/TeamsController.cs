using CollabSpaceAI.Application.DTOs.Teams;
using CollabSpaceAI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CollabSpaceAI.API.Controllers
{
    [ApiController]
    [Route("api/teams")]
    [Authorize]
    public class TeamsController : ControllerBase
    {
        private readonly ITeamService _teamService;

        public TeamsController(ITeamService teamService)
        {
            _teamService = teamService;
        }

        private string GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        }

        [HttpPost]
        [ProducesResponseType(typeof(TeamResponseDto), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateTeam([FromBody] CreateTeamDto dto)
        {
            var result = await _teamService.CreateTeamAsync(dto, GetCurrentUserId());
            return CreatedAtAction(nameof(GetTeamById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(TeamResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateTeam(int id, [FromBody] UpdateTeamDto dto)
        {
            var result = await _teamService.UpdateTeamAsync(id, dto, GetCurrentUserId());
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> DeleteTeam(int id)
        {
            await _teamService.DeleteTeamAsync(id, GetCurrentUserId());
            return NoContent();
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TeamResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTeamById(int id)
        {
            var result = await _teamService.GetTeamByIdAsync(id);
            return Ok(result);
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<TeamResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllTeams()
        {
            var result = await _teamService.GetAllTeamsAsync();
            return Ok(result);
        }

        [HttpPost("{id}/members")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> AddMemberToTeam(int id, [FromBody] AddTeamMemberDto dto)
        {
            await _teamService.AddMemberToTeamAsync(id, dto.UserId, GetCurrentUserId());
            return Ok(new { message = "Member added to team successfully." });
        }

        [HttpDelete("{id}/members/{userId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> RemoveMemberFromTeam(int id, string userId)
        {
            await _teamService.RemoveMemberFromTeamAsync(id, userId, GetCurrentUserId());
            return Ok(new { message = "Member removed from team successfully." });
        }

        [HttpGet("{id}/members")]
        [ProducesResponseType(typeof(List<TeamMemberResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTeamMembers(int id)
        {
            var result = await _teamService.GetTeamMembersAsync(id);
            return Ok(result);
        }
    }
}
