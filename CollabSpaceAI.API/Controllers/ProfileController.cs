using CollabSpaceAI.Application.DTOs.Profile;
using CollabSpaceAI.Application.DTOs.Users;
using CollabSpaceAI.Application.Interfaces.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace CollabSpaceAI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService profileService;

        public ProfileController(IProfileService _profileService)
        {
            profileService = _profileService;
        }
        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // GET api/Profile
        [HttpGet]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<ActionResult<ProfileDto>> GetProfile()
        {
            var profile = await profileService.GetProfileAsync(CurrentUserId);

            if (profile == null)
                return NotFound(new { message = "User not found." });

            return Ok(profile);
        }

        // PUT api/Profile
        [HttpPut]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> UpdateProfile(UpdateProfileDto dto)
        {
            var result = await profileService.UpdateProfileAsync(CurrentUserId, dto);

            if (!result.Success)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }

        // PUT api/Profile/Change_Password
        [HttpPut("Change_Password")]
        [EnableRateLimiting("ChangePasswordPolicy")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var result = await profileService.ChangePasswordAsync(CurrentUserId, dto);

            if (!result.Success)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }
    }
}