using CollabSpaceAI.Application.DTOs.Teams;

namespace CollabSpaceAI.Application.Interfaces
{
    public interface ITeamService
    {
        Task<TeamResponseDto> CreateTeamAsync(CreateTeamDto dto, string currentUserId);
        Task<TeamResponseDto> UpdateTeamAsync(int teamId, UpdateTeamDto dto, string currentUserId);
        Task DeleteTeamAsync(int teamId, string currentUserId);
        Task<TeamResponseDto> GetTeamByIdAsync(int teamId);
        Task<List<TeamResponseDto>> GetAllTeamsAsync();
        Task AddMemberToTeamAsync(int teamId, string userId, string currentUserId);
        Task RemoveMemberFromTeamAsync(int teamId, string userId, string currentUserId);
        Task<List<TeamMemberResponseDto>> GetTeamMembersAsync(int teamId);
    }
}
