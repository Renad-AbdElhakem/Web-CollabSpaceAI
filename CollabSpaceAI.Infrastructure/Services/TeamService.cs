using CollabSpaceAI.Application.DTOs.Teams;
using CollabSpaceAI.Application.Interfaces;
using CollabSpaceAI.Domain.Entities.Teams;
using CollabSpaceAI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CollabSpaceAI.Infrastructure.Services
{
    public class TeamService : ITeamService
    {
        private readonly CollabSpaceAIDbContext _context;

        public TeamService(CollabSpaceAIDbContext context)
        {
            _context = context;
        }

        public async Task<TeamResponseDto> CreateTeamAsync(CreateTeamDto dto, string currentUserId)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new ArgumentException("Team name is required.");
            }

            var trimmedName = dto.Name.Trim();
            var exists = await _context.Teams.AnyAsync(t => t.Name.ToLower() == trimmedName.ToLower() && !t.IsDeleted);
            if (exists)
            {
                throw new ArgumentException($"A team with the name '{trimmedName}' already exists.");
            }

            var team = new Team
            {
                Name = trimmedName,
                Description = dto.Description?.Trim(),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = currentUserId,
                IsDeleted = false
            };

            await _context.Teams.AddAsync(team);
            await _context.SaveChangesAsync();

            return new TeamResponseDto
            {
                Id = team.Id,
                Name = team.Name,
                Description = team.Description,
                CreatedAt = team.CreatedAt,
                MembersCount = 0,
                Members = new List<TeamMemberResponseDto>()
            };
        }

        public async Task<TeamResponseDto> UpdateTeamAsync(int teamId, UpdateTeamDto dto, string currentUserId)
        {
            var team = await _context.Teams.FirstOrDefaultAsync(t => t.Id == teamId && !t.IsDeleted);
            if (team == null)
            {
                throw new KeyNotFoundException($"Team with ID {teamId} was not found.");
            }

            var trimmedName = dto.Name.Trim();
            var duplicate = await _context.Teams.AnyAsync(t => t.Id != teamId && t.Name.ToLower() == trimmedName.ToLower() && !t.IsDeleted);
            if (duplicate)
            {
                throw new ArgumentException($"Another team with the name '{trimmedName}' already exists.");
            }

            team.Name = trimmedName;
            team.Description = dto.Description?.Trim();
            team.UpdatedAt = DateTime.UtcNow;
            team.UpdatedBy = currentUserId;

            await _context.SaveChangesAsync();

            var membersCount = await _context.TeamMembers.CountAsync(tm => tm.TeamId == teamId);

            return new TeamResponseDto
            {
                Id = team.Id,
                Name = team.Name,
                Description = team.Description,
                CreatedAt = team.CreatedAt,
                MembersCount = membersCount
            };
        }

        public async Task DeleteTeamAsync(int teamId, string currentUserId)
        {
            var team = await _context.Teams.FirstOrDefaultAsync(t => t.Id == teamId && !t.IsDeleted);
            if (team == null)
            {
                throw new KeyNotFoundException($"Team with ID {teamId} was not found.");
            }

            team.IsDeleted = true;
            team.DeletedAt = DateTime.UtcNow;
            team.DeletedBy = currentUserId;

            await _context.SaveChangesAsync();
        }

        public async Task<TeamResponseDto> GetTeamByIdAsync(int teamId)
        {
            var team = await _context.Teams
                .Include(t => t.TeamMembers)
                    .ThenInclude(tm => tm.User)
                .FirstOrDefaultAsync(t => t.Id == teamId && !t.IsDeleted);

            if (team == null)
            {
                throw new KeyNotFoundException($"Team with ID {teamId} was not found.");
            }

            return new TeamResponseDto
            {
                Id = team.Id,
                Name = team.Name,
                Description = team.Description,
                CreatedAt = team.CreatedAt,
                MembersCount = team.TeamMembers.Count,
                Members = team.TeamMembers.Select(tm => new TeamMemberResponseDto
                {
                    UserId = tm.UserId,
                    UserName = tm.User.UserName ?? string.Empty,
                    Email = tm.User.Email,
                    JobTitle = tm.User.JobTitle,
                    ProfilePictureUrl = tm.User.ProfilePictureUrl,
                    JoinedAt = tm.JoinedAt
                }).ToList()
            };
        }

        public async Task<List<TeamResponseDto>> GetAllTeamsAsync()
        {
            var teams = await _context.Teams
                .Where(t => !t.IsDeleted)
                .Select(t => new TeamResponseDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Description = t.Description,
                    CreatedAt = t.CreatedAt,
                    MembersCount = t.TeamMembers.Count
                })
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return teams;
        }

        public async Task AddMemberToTeamAsync(int teamId, string userId, string currentUserId)
        {
            var teamExists = await _context.Teams.AnyAsync(t => t.Id == teamId && !t.IsDeleted);
            if (!teamExists)
            {
                throw new KeyNotFoundException($"Team with ID {teamId} was not found.");
            }

            var userExists = await _context.Users.AnyAsync(u => u.Id == userId && !u.IsDeleted);
            if (!userExists)
            {
                throw new KeyNotFoundException($"User with ID {userId} was not found or is inactive.");
            }

            var alreadyMember = await _context.TeamMembers.AnyAsync(tm => tm.TeamId == teamId && tm.UserId == userId);
            if (alreadyMember)
            {
                throw new ArgumentException("The specified user is already a member of this team.");
            }

            var member = new TeamMember
            {
                TeamId = teamId,
                UserId = userId,
                JoinedAt = DateTime.UtcNow
            };

            await _context.TeamMembers.AddAsync(member);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveMemberFromTeamAsync(int teamId, string userId, string currentUserId)
        {
            var teamExists = await _context.Teams.AnyAsync(t => t.Id == teamId && !t.IsDeleted);
            if (!teamExists)
            {
                throw new KeyNotFoundException($"Team with ID {teamId} was not found.");
            }

            var member = await _context.TeamMembers.FirstOrDefaultAsync(tm => tm.TeamId == teamId && tm.UserId == userId);
            if (member == null)
            {
                throw new KeyNotFoundException("The specified user is not a member of this team.");
            }

            _context.TeamMembers.Remove(member);
            await _context.SaveChangesAsync();
        }

        public async Task<List<TeamMemberResponseDto>> GetTeamMembersAsync(int teamId)
        {
            var teamExists = await _context.Teams.AnyAsync(t => t.Id == teamId && !t.IsDeleted);
            if (!teamExists)
            {
                throw new KeyNotFoundException($"Team with ID {teamId} was not found.");
            }

            var members = await _context.TeamMembers
                .Where(tm => tm.TeamId == teamId)
                .Include(tm => tm.User)
                .Select(tm => new TeamMemberResponseDto
                {
                    UserId = tm.UserId,
                    UserName = tm.User.UserName ?? string.Empty,
                    Email = tm.User.Email,
                    JobTitle = tm.User.JobTitle,
                    ProfilePictureUrl = tm.User.ProfilePictureUrl,
                    JoinedAt = tm.JoinedAt
                })
                .ToListAsync();

            return members;
        }
    }
}
