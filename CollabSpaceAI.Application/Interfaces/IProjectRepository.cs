using CollabSpaceAI.Domain.Entities.Projects;

namespace CollabSpaceAI.Application.Interfaces
{
    public interface IProjectRepository
    {
        Task<bool> ExistsAsync(int projectId);
        Task<Project?> GetProjectWithTasksAsync(int projectId);

    }
}