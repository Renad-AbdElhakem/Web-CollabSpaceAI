
using System.Security.Claims;
using CollabSpaceAI.Application.DTOs.AI;
using CollabSpaceAI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollabSpaceAI.API.Controllers
{
    [ApiController]
    [Route("api/ai")]
    [Authorize]
    public class AskAIController : ControllerBase
    {
        private readonly IAskAIService _askAIService;

        public AskAIController(IAskAIService askAIService)
        {
            _askAIService = askAIService;
        }

        [HttpPost("ask")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Ask([FromBody] AskAIRequestDto dto)
        {
            var currentUserId =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized("User is not authenticated.");
            }

            var result = await _askAIService.AskAsync(
                dto,
                currentUserId);

            return Ok(result);
        }
    }
}
