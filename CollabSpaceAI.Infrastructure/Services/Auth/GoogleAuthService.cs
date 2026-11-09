using Google.Apis.Auth;
using CollabSpaceAI.Application.Interfaces.Auth;
using CollabSpaceAI.Application.DTOs.Auth;
using CollabSpaceAI.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace CollabSpaceAI.Infrastructure.Services.Auth
{
    public class GoogleAuthService : IGoogleAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;

        public GoogleAuthService(UserManager<ApplicationUser> userManager, ITokenService tokenService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
        }

        public async Task<TokenDto?> AuthenticateGoogleUserAsync(string idToken)
        {
            GoogleJsonWebSignature.Payload payload;
            try
            {
                payload = await GoogleJsonWebSignature.ValidateAsync(idToken);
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