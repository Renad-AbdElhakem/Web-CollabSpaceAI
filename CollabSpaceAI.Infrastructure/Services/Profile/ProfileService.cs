using CollabSpaceAI.Application.DTOs.Profile;
using CollabSpaceAI.Application.Interfaces.Auth;
using CollabSpaceAI.Domain.Enums;
using CollabSpaceAI.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;

namespace CollabSpaceAI.Infrastructure.Services.Profile
{
    public class ProfileService : IProfileService
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly CollabSpaceAIDbContext context;

        public ProfileService(UserManager<ApplicationUser> _userManager, CollabSpaceAIDbContext _context)
        {
            userManager = _userManager;
            context = _context;
        }

        //GetProfile
        public async Task<ProfileDto?> GetProfileAsync(string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted) return null;

            var teams = await context.TeamMembers
                .Where(tm => tm.UserId == userId && !tm.Team.IsDeleted)
                .Select(tm =>
                new UserTeamDto
                {
                    Id = tm.Team.Id,
                    Name = tm.Team.Name
                })
                .ToListAsync();

            var tasksQuery = context.TaskItems.AsNoTracking().Where(t => t.AssignedToId == userId && !t.IsDeleted);

            var totalTasks = await tasksQuery.CountAsync();

            var completedTasks = await tasksQuery.CountAsync(t => t.Status == Task_Status.Completed);

            return new ProfileDto
            {
                Id = user.Id,
                FullName = user.FullName,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                JobTitle = user.JobTitle,
                YearsOfExperience = user.YearsOfExperience,
                Phone = user.PhoneNumber,
                ProfilePictureUrl = user.ProfilePictureUrl,
                Role = user.Role.ToString(),
                Teams = teams,

                Stats = new ProfileStatsDto
                {
                    CompletedTasks = completedTasks,
                    TotalTasks = totalTasks
                }
            };
        }

        //UpdateProfile
        public async Task<(bool Success, string Message)> UpdateProfileAsync(string userId, UpdateProfileDto dto)
        {
            var user = await userManager.FindByIdAsync(userId);

            if (user == null || user.IsDeleted)
                return (false, "User not found.");

            if (!string.Equals(user.UserName, dto.UserName, StringComparison.OrdinalIgnoreCase))
            {
                var existing = await userManager.FindByNameAsync(dto.UserName);

                if (existing != null && existing.Id != user.Id)
                    return (false, "User name is already taken.");

                var nameResult = await userManager.SetUserNameAsync(user, dto.UserName);

                if (!nameResult.Succeeded)
                    return (false, string.Join(" ", nameResult.Errors.Select(e => e.Description)));
            }

            if (!string.Equals(user.Email, dto.Email, StringComparison.OrdinalIgnoreCase))
            {
                var existingEmail = await userManager.FindByEmailAsync(dto.Email);

                if (existingEmail != null && existingEmail.Id != user.Id)
                    return (false, "Email is already in use.");

                var emailResult = await userManager.SetEmailAsync(user, dto.Email);

                if (!emailResult.Succeeded)
                    return (false, string.Join(" ", emailResult.Errors.Select(e => e.Description)));
            }

            user.FullName = dto.FullName;
            user.JobTitle = dto.JobTitle;
            user.YearsOfExperience = dto.YearsOfExperience;
            user.PhoneNumber = dto.PhoneNumber;
            user.ProfilePictureUrl = dto.ProfilePictureUrl;
            user.UpdatedAt = DateTime.UtcNow;
            user.UpdatedBy = userId;

            var result = await userManager.UpdateAsync(user);

            if (!result.Succeeded)
                return (false, string.Join(" ", result.Errors.Select(e => e.Description)));

            return (true, "Profile updated successfully.");
        }

        //ChangePassword
        public async Task<(bool Success, string Message)> ChangePasswordAsync(string userId, ChangePasswordDto dto)
        {
            var user = await userManager.FindByIdAsync(userId);

            if (user == null || user.IsDeleted)
                return (false, "User not found.");

            var result = await userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);

            if (!result.Succeeded)
                return (false, string.Join(" ", result.Errors.Select(e => e.Description)));

            user.RefreshToken = string.Empty;
            user.RefreshTokenExpireTime = null;

            var updateResult = await userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
                return (false, "Password was changed, but the session could not be cleared.");

            return (true, "Password changed successfully.");
        }
    }
}