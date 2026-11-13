using CollabSpaceAI.Application.DTOs.Auth;

namespace CollabSpaceAI.Application.Interfaces.Auth
{
    public interface IAuthService
    {
        Task<(bool Succeeded, IEnumerable<string> Errors)> RegisterAsync(RegisterDto registerDto);
        Task<TokenDto?> LoginAsync(LoginDto loginDto);

        Task<TokenDto?> RefreshTokenAsync(RefreshTokenDto refreshTokenDto);
        Task<bool> LogoutAsync(string userId);
        Task ForgotPasswordAsync(ForgotPasswordDto dto);
        Task<(bool Success, string Message)> ResetPasswordAsync(ResetPasswordDto dto);
    }
}

