using CollabSpaceAI.Application.Interfaces.Repositories;
using CollabSpaceAI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CollabSpaceAI.Infrastructure.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly CollabSpaceAIDbContext _context;

        public ProjectRepository(CollabSpaceAIDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsAsync(
            int projectId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Projects.AnyAsync(
                p => p.Id == projectId && !p.IsDeleted,
                cancellationToken);
        }
    }
}