using CollabSpaceAI.Application.DTOs.Users;
using CollabSpaceAI.Application.Interfaces.Auth;
using CollabSpaceAI.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace CollabSpaceAI.Infrastructure.Services.Auth
{
    public class AdminUserService : IAdminUserService
    {
        private readonly UserManager<ApplicationUser> userManager;

        public AdminUserService(UserManager<ApplicationUser> _userManager)
        {
            userManager = _userManager;
        }

        public async Task<(bool Success, string Message)> CreateUserAsync(CreateUserDto dto, string createdBy)
        {
            if (await userManager.FindByNameAsync(dto.UserName) != null)
                return (false, "User name is already taken.");

            if (await userManager.FindByEmailAsync(dto.Email) != null)
                return (false, "Email is already registered.");

            var user = new ApplicationUser
            {
                UserName = dto.UserName,
                Email = dto.Email,
                JobTitle = dto.JobTitle,
                YearsOfExperience = dto.YearsOfExperience,
                Role = dto.Role,
                CreatedBy = createdBy
            };

            var result = await userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                return (false, string.Join(" ", result.Errors.Select(e => e.Description)));

            return (true, "User created successfully.");
        }

        public async Task<(List<UserListItemDto> Users, int TotalCount)> GetUsersAsync(string? search, int page = 1, int pageSize = 10)
        {
            var query = userManager.Users.Where(u => !u.IsDeleted && u.Role != UserRole.Admin);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(u => u.UserName!.Contains(search) || u.Email!.Contains(search));
            }

            var totalCount = await query.CountAsync();

            var users = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new UserListItemDto
                {
                    Id = u.Id,
                    UserName = u.UserName ?? string.Empty,
                    Email = u.Email ?? string.Empty,
                    Role = u.Role.ToString(),
                    IsActive = u.IsActive
                })
                .ToListAsync();

            return (users, totalCount);
        }

        public async Task<UserDetailsDto?> GetUserByIdAsync(string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted) return null;

            return new UserDetailsDto
            {
                Id = user.Id,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Role = user.Role.ToString(),
                IsActive = user.IsActive,
                JobTitle = user.JobTitle,
                YearsOfExperience = user.YearsOfExperience,
                ProfilePictureUrl = user.ProfilePictureUrl,
                CreatedAt = user.CreatedAt
            };
        }

        public async Task<bool> ChangeRoleAsync(string userId, UserRole role)
        {
            if (!Enum.IsDefined(typeof(UserRole), role) || role == UserRole.Admin)
                return false;

            var user = await userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted) return false;

            user.Role = role;
            user.UpdatedAt = DateTime.UtcNow;

            var result = await userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<bool> SetActiveAsync(string userId, bool isActive)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted) return false;

            user.IsActive = isActive;
            user.UpdatedAt = DateTime.UtcNow;

            if (!isActive)
            {
                user.RefreshToken = string.Empty;
                user.RefreshTokenExpireTime = null;
            }

            var result = await userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<bool> DeleteUserAsync(string userId, string deletedBy)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted) return false;

            user.IsDeleted = true;
            user.IsActive = false;
            user.DeletedAt = DateTime.UtcNow;
            user.DeletedBy = deletedBy;


            user.RefreshToken = string.Empty;
            user.RefreshTokenExpireTime = null;

            var result = await userManager.UpdateAsync(user);
            return result.Succeeded;
        }
    }
}