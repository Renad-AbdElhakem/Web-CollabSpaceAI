
using CollabSpaceAI.Application.Interfaces;
using CollabSpaceAI.Domain.Entities.Projects;
using CollabSpaceAI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CollabSpaceAI.Infrastructure.Services
{
    public class ReportsRepository : IReportsRepository
    {
        private readonly CollabSpaceAIDbContext _context;

        public ReportsRepository(CollabSpaceAIDbContext context)
        {
            _context = context;
        }

        public async Task<List<TaskItem>> GetReportTasksAsync(
            string currentUserId)
        {
            return await _context.Set<TaskItem>()
                .AsNoTracking()
                .Where(t =>
                    !t.IsDeleted &&
                    !t.Project.IsDeleted &&
                    !t.Team.IsDeleted)
                .Where(t => t.Project.ProjectTeams.Any(pt =>
                    pt.Team.TeamMembers.Any(tm =>
                        tm.UserId == currentUserId)))
                .Include(t => t.Team)
                .Include(t => t.AssignedTo)
                .ToListAsync();
        }
    }
}
