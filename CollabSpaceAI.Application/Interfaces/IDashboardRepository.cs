
using CollabSpaceAI.Domain.Entities.Projects;

namespace CollabSpaceAI.Application.Interfaces
{
    public interface IDashboardRepository
    {
        Task<int> GetTotalProjectsAsync(string currentUserId, bool isAdmin);

        Task<List<TaskItem>> GetTasksAsync(string currentUserId, bool isAdmin);
    }
}
