using CollabSpaceAI.Application.DTOs.Auth;

namespace CollabSpaceAI.Application.Interfaces.Auth
{
    public interface IGoogleAuthService
    {
        Task<TokenDto?> AuthenticateGoogleUserAsync(string idToken);
    }
}