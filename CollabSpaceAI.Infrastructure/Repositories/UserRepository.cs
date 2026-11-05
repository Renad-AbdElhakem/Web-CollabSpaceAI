using CollabSpaceAI.Application.Interfaces.Repositories;
using CollabSpaceAI.Domain.Entities.App;
using CollabSpaceAI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CollabSpaceAI.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly CollabSpaceAIDbContext _context;

        public UserRepository(CollabSpaceAIDbContext context)
        {
            _context = context;
        }

        public async Task<ApplicationUser?> GetByIdAsync(
            string userId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    u => u.Id == userId
                         && !u.IsDeleted
                         && u.IsActive,
                    cancellationToken);
        }
    }
}