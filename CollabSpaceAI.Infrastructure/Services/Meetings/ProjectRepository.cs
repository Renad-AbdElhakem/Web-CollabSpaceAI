using CollabSpaceAI.Application.Interfaces;
using CollabSpaceAI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CollabSpaceAI.Infrastructure.Services.Meetings
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly CollabSpaceAIDbContext _context;

        public ProjectRepository(CollabSpaceAIDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsAsync(int projectId )
        {
            return await _context.Projects.AnyAsync(p => p.Id == projectId && !p.IsDeleted);
        }


        
        public async Task<Project?> GetProjectWithTasksAsync(int projectId)
        {
            return await _context.Set<Project>()
                .AsNoTracking()
                .Include(p => p.TaskItems)
                .Include(p => p.ProjectTeams)
                    .ThenInclude(pt => pt.Team)
                        .ThenInclude(team => team.TeamMembers)
                .FirstOrDefaultAsync(p => p.Id == projectId);
        }


    }
}