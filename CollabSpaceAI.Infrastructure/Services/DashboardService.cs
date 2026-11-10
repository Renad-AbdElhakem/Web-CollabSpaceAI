
using CollabSpaceAI.Application.DTOs.Dashboard;
using CollabSpaceAI.Application.Interfaces;
using CollabSpaceAI.Domain.Enums;

namespace CollabSpaceAI.Infrastructure.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;

        public DashboardService(
            IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public async Task<DashboardStatisticsDto> GetStatisticsAsync(
            string currentUserId)
        {
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                throw new UnauthorizedAccessException(
                    "User is not authenticated.");
            }

            int totalProjects =
                await _dashboardRepository
                    .GetTotalProjectsAsync(currentUserId);

            var tasks =
                await _dashboardRepository
                    .GetTasksAsync(currentUserId);

            int totalTasks = tasks.Count;

            int completedTasks = tasks.Count(t =>
                t.Status == Task_Status.Completed);

            int pendingTasks = tasks.Count(t =>
                t.Status == Task_Status.Pending);

            int inProgressTasks = tasks.Count(t =>
                t.Status == Task_Status.InProgress);

            int inReviewTasks = tasks.Count(t =>
                t.Status == Task_Status.InReview);

            var now = DateTime.UtcNow;

            int overdueTasks = tasks.Count(t =>
                t.Status != Task_Status.Completed &&
                t.EndDate < now);

            double completionRate = totalTasks == 0
                ? 0
                : Math.Round(
                    (double)completedTasks / totalTasks * 100,
                    2);

            return new DashboardStatisticsDto
            {
                TotalProjects = totalProjects,
                TotalTasks = totalTasks,
                PendingTasks = pendingTasks,
                InProgressTasks = inProgressTasks,
                InReviewTasks = inReviewTasks,
                CompletedTasks = completedTasks,
                OverdueTasks = overdueTasks,
                CompletionRate = completionRate
            };
        }
    }
}
