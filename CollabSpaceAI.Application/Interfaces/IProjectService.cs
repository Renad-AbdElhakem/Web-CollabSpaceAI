using CollabSpaceAI.Application.DTOs.Projects;
using CollabSpaceAI.Application.DTOs.Teams;

namespace CollabSpaceAI.Application.Interfaces
{
    public interface IProjectService
    {
        Task<ProjectResponseDto> CreateProjectAsync(CreateProjectDto dto, string currentUserId);
        Task<ProjectResponseDto> UpdateProjectAsync(int projectId, UpdateProjectDto dto, string currentUserId);
        Task DeleteProjectAsync(int projectId, string currentUserId);
        Task<ProjectResponseDto> GetProjectByIdAsync(int projectId);
        Task<List<ProjectResponseDto>> GetAllProjectsAsync(ProjectFilterDto? filter = null);
        Task AssignTeamsToProjectAsync(int projectId, List<int> teamIds, string currentUserId);
        Task RemoveTeamFromProjectAsync(int projectId, int teamId, string currentUserId);
        Task<List<TeamResponseDto>> GetProjectTeamsAsync(int projectId);
        Task<ProjectOverviewDto> GetProjectOverviewAsync(int projectId);
    }
}
