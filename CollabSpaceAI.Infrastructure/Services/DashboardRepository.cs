
using CollabSpaceAI.Application.Interfaces;
using CollabSpaceAI.Domain.Entities.Projects;
using CollabSpaceAI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CollabSpaceAI.Infrastructure.Services
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly CollabSpaceAIDbContext _context;

        public DashboardRepository(CollabSpaceAIDbContext context)
        {
            _context = context;
        }

        public async Task<int> GetTotalProjectsAsync(
            string currentUserId)
        {
            return await _context.Set<Project>()
                .AsNoTracking()
                .Where(p => !p.IsDeleted)
                .Where(p => p.ProjectTeams.Any(pt =>
                    pt.Team.TeamMembers.Any(tm =>
                        tm.UserId == currentUserId)))
                .CountAsync();
        }

        public async Task<List<TaskItem>> GetTasksAsync(string currentUserId)
        {
            return await _context.Set<TaskItem>()
                .AsNoTracking()
                .Where(t => !t.IsDeleted && !t.Project.IsDeleted)
                .Where(t => t.Project.ProjectTeams.Any(pt =>
                    pt.Team.TeamMembers.Any(tm =>
                        tm.UserId == currentUserId)))
                .ToListAsync();
        }
    }
}
