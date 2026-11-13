using CollabSpaceAI.Application.DTOs.Users;
using CollabSpaceAI.Domain.Enums;

namespace CollabSpaceAI.Application.Interfaces.Auth
{
    public interface IAdminUserService
    {
        Task<(bool Success, IEnumerable<string> Errors)> CreateUserAsync(CreateUserDto dto, string createdBy);
        Task<(List<UserListItemDto> Users, int TotalCount)> GetUsersAsync(string? search, int page = 1, int pageSize = 10);
        Task<UserDetailsDto?> GetUserByIdAsync(string userId);
        Task<bool> ChangeRoleAsync(string userId, UserRole role);
        Task<bool> SetActiveAsync(string userId, bool isActive);
        Task<bool> DeleteUserAsync(string userId, string deletedBy);
    }
}