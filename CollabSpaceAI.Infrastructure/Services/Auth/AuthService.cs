using CollabSpaceAI.Application.DTOs.Auth;
using CollabSpaceAI.Application.Interfaces.Auth;
using CollabSpaceAI.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CollabSpaceAI.Infrastructure.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly ITokenService tokenService;
        private readonly IConfiguration configuration;
        private readonly ILogger<AuthService> logger;
        private readonly IEmailService emailService;

        public AuthService(UserManager<ApplicationUser> _userManager, ITokenService _tokenService, IConfiguration _configuration,
                           ILogger<AuthService> _logger, IEmailService _emailService)
        {
            userManager = _userManager;
            tokenService = _tokenService;
            configuration = _configuration;
            logger = _logger;
            emailService = _emailService;
        }

        // Register
        public async Task<(bool Succeeded, IEnumerable<string> Errors)> RegisterAsync(RegisterDto registerDto)
        {
            var existingEmail = await userManager.FindByEmailAsync(registerDto.Email);

            if (existingEmail != null)
                return (false, new[] { "Email is already registered." });

            var isFirstUser = !await userManager.Users.AnyAsync();

            var user = new ApplicationUser
            {
                FullName = registerDto.FullName,
                UserName = registerDto.Email,
                Email = registerDto.Email,
                PhoneNumber = registerDto.PhoneNumber,
                JobTitle = registerDto.JobTitle,
                YearsOfExperience = registerDto.YearsOfExperience,
                ProfilePictureUrl = registerDto.ProfilePictureUrl,
                Role = isFirstUser ? UserRole.Admin : UserRole.TeamMember,
                RefreshToken = string.Empty,
                RefreshTokenExpireTime = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(user, registerDto.Password);

            if (!result.Succeeded)
                return (false, result.Errors.Select(e => e.Description));

            return (true, Enumerable.Empty<string>());
        }

        // Login
        public async Task<TokenDto?> LoginAsync(LoginDto loginDto)
        {
            var user = await userManager.FindByEmailAsync(loginDto.Email);

            if (user == null) return null;

            var isPasswordValid = await userManager.CheckPasswordAsync(user, loginDto.Password);
            if (!isPasswordValid) return null;

            if (user.IsDeleted || !user.IsActive) return null;

            return await SaveNewTokensAsync(user);
        }

        // Refresh Token
        public async Task<TokenDto?> RefreshTokenAsync(RefreshTokenDto refreshTokenDto)
        {
            var user = await userManager.Users.FirstOrDefaultAsync(x => x.RefreshToken == refreshTokenDto.RefreshToken);

            if (user == null) return null;
            if (user.IsDeleted || !user.IsActive) return null;

            if (user.RefreshTokenExpireTime == null || user.RefreshTokenExpireTime <= DateTime.UtcNow)
                return null;

            return await SaveNewTokensAsync(user);
        }

        // Logout
        public async Task<bool> LogoutAsync(string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null) return false;

            user.RefreshToken = string.Empty;
            user.RefreshTokenExpireTime = null;

            var result = await userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        // Forgot Password
        public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await userManager.FindByEmailAsync(dto.Email);

            if (user == null || user.IsDeleted || !user.IsActive)
                return;

            var token = await userManager.GeneratePasswordResetTokenAsync(user);

            var resetPasswordUrl = configuration["Frontend:ResetPasswordUrl"];

            var resetLink = $"{resetPasswordUrl}?email={Uri.EscapeDataString(user.Email!)}&token={Uri.EscapeDataString(token)}";

            var body = $@"
                <h2>Reset Your Password</h2>
                <p>Hello {user.FullName},</p>
                <p>Click the link below to reset your password:</p>
                <a href='{resetLink}'>Reset Password</a>
             ";

            await emailService.SendEmailAsync(user.Email!, "Reset Your Password", body);
        }

        // Reset Password
        public async Task<(bool Success, string Message)> ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await userManager.FindByEmailAsync(dto.Email);
            if (user == null || user.IsDeleted || !user.IsActive)
                return (false, "Invalid or expired reset link.");

            var result = await userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(" ", result.Errors.Select(e => e.Description));
                return (false, errors);
            }

            user.RefreshToken = string.Empty;
            user.RefreshTokenExpireTime = null;

            var updateResult = await userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
                return (false, "Password was reset, but the session could not be cleared.");

            return (true, "Password has been reset successfully.");
        }

        private async Task<TokenDto?> SaveNewTokensAsync(ApplicationUser user)
        {
            var tokens = tokenService.GenerateTokens(user);

            user.RefreshToken = tokens.RefreshToken;
            user.RefreshTokenExpireTime = tokens.RefreshTokenExpiresAt;

            var updateResult = await userManager.UpdateAsync(user);
            if (!updateResult.Succeeded) return null;

            return tokens;
        }
    }
}