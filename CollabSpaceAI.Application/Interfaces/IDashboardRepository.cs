
using CollabSpaceAI.Domain.Entities.Projects;

namespace CollabSpaceAI.Application.Interfaces
{
    public interface IDashboardRepository
    {
        Task<int> GetTotalProjectsAsync(string currentUserId);

        Task<List<TaskItem>> GetTasksAsync(string currentUserId);
    }
}
