using CollabSpaceAI.Application.DTOs.Auth;
using CollabSpaceAI.Application.Interfaces.Auth;
using CollabSpaceAI.Domain.Enums;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace CollabSpaceAI.Infrastructure.Services.Auth
{
    public class GoogleAuthService : IGoogleAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;

        public GoogleAuthService(UserManager<ApplicationUser> userManager, ITokenService tokenService, IConfiguration configuration)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _configuration = configuration;
        }

        public async Task<TokenDto?> AuthenticateGoogleUserAsync(string idToken)
        {
            GoogleJsonWebSignature.Payload payload;
            try
            {
                var settings = new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { _configuration["Authentication:Google:ClientId"] }
                };

                payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);
            }
            catch
            {
                return null; 
            }

            var user = await _userManager.FindByEmailAsync(payload.Email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    FullName = payload.Name,
                    UserName = payload.Email.Split('@')[0] + "_" + Guid.NewGuid().ToString()[..4],
                    Email = payload.Email,
                    EmailConfirmed = true,
                    ProfilePictureUrl = payload.Picture,
                    Role = UserRole.TeamMember,
                    IsActive = true
                };

                var createResult = await _userManager.CreateAsync(user);
                if (!createResult.Succeeded) return null;
            }

            var tokens = _tokenService.GenerateTokens(user);

            user.RefreshToken = tokens.RefreshToken;
            user.RefreshTokenExpireTime = tokens.RefreshTokenExpiresAt;

            await _userManager.UpdateAsync(user);

            return tokens;
        }
    }
}