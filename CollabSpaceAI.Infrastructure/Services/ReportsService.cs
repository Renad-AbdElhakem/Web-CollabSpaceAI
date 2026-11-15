using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CollabSpaceAI.Application.DTOs.Reports;
using CollabSpaceAI.Application.Interfaces;
using CollabSpaceAI.Domain.Enums;

namespace CollabSpaceAI.Infrastructure.Services
{
    public class ReportsService : IReportsService
    {
        private readonly IReportsRepository _reportsRepository;

        public ReportsService(IReportsRepository reportsRepository)
        {
            _reportsRepository = reportsRepository;
        }

        public async Task<List<TeamProductivityDto>> GetTeamProductivityAsync(string currentUserId)
        {
            ValidateUser(currentUserId);

            var tasks = await _reportsRepository
                .GetReportTasksAsync(currentUserId);

            var now = DateTime.UtcNow;

            return tasks
                .GroupBy(t => t.TeamId)
                .Select(group =>
                {
                    int total = group.Count();

                    int completed = group.Count(t =>
                        t.Status == Task_Status.Completed);

                    return new TeamProductivityDto
                    {
                        TeamId = group.Key,
                        TeamName = group.First().Team.Name,

                        TotalTasks = total,
                        CompletedTasks = completed,

                        InProgressTasks = group.Count(t =>
                            t.Status == Task_Status.InProgress),

                        OverdueTasks = group.Count(t =>
                            t.Status != Task_Status.Completed &&
                            t.EndDate < now),

                        CompletionRate = CalculateRate(
                            completed, total)
                    };
                })
                .OrderByDescending(x => x.CompletionRate)
                .ToList();
        }

        public async Task<List<MemberProductivityDto>> GetMemberProductivityAsync(string currentUserId)
        {
            ValidateUser(currentUserId);

            var tasks = await _reportsRepository
                .GetReportTasksAsync(currentUserId);

            var now = DateTime.UtcNow;

            return tasks
                .Where(t => !string.IsNullOrEmpty(t.AssignedToId))
                .GroupBy(t => t.AssignedToId)
                .Select(group =>
                {
                    int total = group.Count();

                    int completed = group.Count(t =>
                        t.Status == Task_Status.Completed);

                    var member = group
                        .FirstOrDefault(t => t.AssignedTo != null)
                        ?.AssignedTo;

                    return new MemberProductivityDto
                    {
                        UserId = group.Key!,
                        UserName = member?.UserName ?? "Unknown User",

                        TotalTasks = total,
                        CompletedTasks = completed,

                        InProgressTasks = group.Count(t =>
                            t.Status == Task_Status.InProgress),

                        OverdueTasks = group.Count(t =>
                            t.Status != Task_Status.Completed &&
                            t.EndDate < now),

                        CompletionRate = CalculateRate(completed, total)
                    };
                })
                .OrderByDescending(x => x.CompletionRate)
                .ToList();
        }

        private static double CalculateRate(int completed, int total)
        {
            if (total == 0)
                return 0;

            return Math.Round(
                (double)completed / total * 100, 2);
        }

        private static void ValidateUser(string currentUserId)
        {
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                throw new UnauthorizedAccessException("User is not authenticated.");
            }
        }
    }
}
