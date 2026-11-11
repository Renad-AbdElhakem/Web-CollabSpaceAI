
using CollabSpaceAI.Application.DTOs.Dashboard;
using CollabSpaceAI.Application.Interfaces;
using CollabSpaceAI.Domain.Enums;

namespace CollabSpaceAI.Infrastructure.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;
        private readonly IUserRepository _userRepository;


        public DashboardService(
            IDashboardRepository dashboardRepository,
            IUserRepository userRepository)
        {
            _dashboardRepository = dashboardRepository;
            _userRepository = userRepository;
        }


        public async Task<DashboardStatisticsDto> GetStatisticsAsync(string currentUserId)
        {
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                throw new UnauthorizedAccessException("User is not authenticated.");
            }

            var user = await _userRepository.GetByIdAsync(currentUserId);

            if (user == null || !user.IsActive || user.IsDeleted)
            {
                throw new UnauthorizedAccessException("User not found or inactive.");
            }

            bool isAdmin = user.Role == UserRole.Admin;

            int totalProjects = await _dashboardRepository
                .GetTotalProjectsAsync(currentUserId, isAdmin);

            var tasks = await _dashboardRepository
                .GetTasksAsync(currentUserId, isAdmin);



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
