
using CollabSpaceAI.Application.DTOs.Dashboard;

namespace CollabSpaceAI.Application.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardStatisticsDto> GetStatisticsAsync(string currentUserId);
    }
}
