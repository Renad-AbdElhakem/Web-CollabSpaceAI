using CollabSpaceAI.Application.DTOs.Profile;
using CollabSpaceAI.Application.DTOs.Users;

namespace CollabSpaceAI.Application.Interfaces.Auth
{
    public interface IProfileService
    {
        Task<ProfileDto?> GetProfileAsync(string userId);
        Task<(bool Success, string Message)> UpdateProfileAsync(string userId, UpdateProfileDto dto);
        Task<(bool Success, string Message)> ChangePasswordAsync(string userId, ChangePasswordDto dto);
    }
}