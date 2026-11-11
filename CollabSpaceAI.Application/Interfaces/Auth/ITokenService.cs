using CollabSpaceAI.Application.DTOs.Auth;
using CollabSpaceAI.Domain.Entities.App;

namespace CollabSpaceAI.Application.Interfaces.Auth
{
    public interface ITokenService
    {
        TokenDto GenerateTokens(ApplicationUser user);
    }
}