using CollabSpaceAI.Application.DTOs.Auth;
using CollabSpaceAI.Application.Interfaces.Auth;
using CollabSpaceAI.Infrastructure.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CollabSpaceAI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService authService;
        private readonly IGoogleAuthService googleAuthService;
        public AuthController(IAuthService _authService, IGoogleAuthService _googleAuthService)
        {
            authService = _authService;
            googleAuthService = _googleAuthService;
        }

        // POST api/Auth/Register
        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var succeeded = await authService.RegisterAsync(dto);

            if (!succeeded)
                return BadRequest(new { message = "Registration failed. User name or email may already exist, or the password is too weak." });

            return Ok(new { message = "Registered successfully." });
        }

        // POST api/Auth/Login
        [HttpPost("Login")]
        public async Task<ActionResult<TokenDto>> Login(LoginDto dto)
        {
            var tokens = await authService.LoginAsync(dto);

            if (tokens == null)
                return Unauthorized(new { message = "Invalid user name/email or password." });

            return Ok(tokens);
        }

        // POST api/Auth/Refresh
        [HttpPost("Refresh")]
        public async Task<ActionResult<TokenDto>> Refresh(RefreshTokenDto dto)
        {
            var tokens = await authService.RefreshTokenAsync(dto);

            if (tokens == null)
                return Unauthorized(new { message = "Invalid or expired refresh token." });

            return Ok(tokens);
        }

        // POST api/Auth/Logout
        [Authorize]
        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            await authService.LogoutAsync(userId);
            return Ok(new { message = "Logged out successfully." });
        }

        // POST api/Auth/Forgot_Password
        [HttpPost("Forgot_Password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            await authService.ForgotPasswordAsync(dto);

            return Ok(new { message = "If the email exists, a reset code has been sent." });
        }

        // POST api/Auth/Reset_Password
        [HttpPost("Reset_Password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            var result = await authService.ResetPasswordAsync(dto);

            if (!result.Success)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }



        [HttpPost("Google_login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginDto dto)
        {
            var tokens = await googleAuthService.AuthenticateGoogleUserAsync(dto.IdToken);
          
            if (tokens == null)
                return Unauthorized(new { message = "Invalid Google token." });
            
            return Ok(tokens);
        }
    }
}