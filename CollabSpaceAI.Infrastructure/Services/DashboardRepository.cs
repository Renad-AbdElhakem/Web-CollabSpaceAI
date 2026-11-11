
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



        public async Task<int> GetTotalProjectsAsync(string currentUserId, bool isAdmin)
        {
            var query = _context.Set<Project>().AsNoTracking().Where(p => !p.IsDeleted);
            if (!isAdmin)
            {
                query = query.Where(p => p.ProjectTeams.Any(pt =>
                    pt.Team.TeamMembers.Any(tm => tm.UserId == currentUserId)));
            }
            return await query.CountAsync();
        }

        public async Task<List<TaskItem>> GetTasksAsync(string currentUserId, bool isAdmin)
        {
            var query = _context.Set<TaskItem>()
                .AsNoTracking()
                .Where(t =>
                    !t.IsDeleted &&
                    !t.Project.IsDeleted);

            if (!isAdmin)
            {
                query = query.Where(t =>
                    t.Project.ProjectTeams.Any(pt =>
                        pt.Team.TeamMembers.Any(tm =>
                            tm.UserId == currentUserId)));
            }

            return await query.ToListAsync();
        }
    }
    
}

        
       

