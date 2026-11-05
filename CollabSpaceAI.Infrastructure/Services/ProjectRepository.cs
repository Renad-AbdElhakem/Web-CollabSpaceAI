using CollabSpaceAI.Application.Interfaces.Repositories;
using CollabSpaceAI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CollabSpaceAI.Infrastructure.Services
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
    }
}