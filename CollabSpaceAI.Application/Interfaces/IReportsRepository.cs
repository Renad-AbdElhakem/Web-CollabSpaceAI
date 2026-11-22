
using CollabSpaceAI.Domain.Entities.Projects;

namespace CollabSpaceAI.Application.Interfaces
{
    public interface IReportsRepository
    {
        Task<List<TaskItem>> GetReportTasksAsync(string currentUserId);
    }
}
