using CollabSpaceAI.Application.DTOs.Auth;

namespace CollabSpaceAI.Application.Interfaces.Auth
{
    public interface IGoogleAuthService
    {
        Task<GoogleUserInfoDto> ValidateGoogleTokenAsync(string idToken);
    }
}