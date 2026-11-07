using CollabSpaceAI.Application.Interfaces.Repositories;
using CollabSpaceAI.Domain.Entities.App;
using CollabSpaceAI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CollabSpaceAI.Infrastructure.Services
{
    public class UserRepository : IUserRepository
    {
        private readonly CollabSpaceAIDbContext _context;

        public UserRepository(CollabSpaceAIDbContext context)
        {
            _context = context;
        }

        public async Task<ApplicationUser?> GetByIdAsync(string userId)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    u => u.Id == userId
                         && !u.IsDeleted
                         && u.IsActive);
        }

        public async Task<List<ApplicationUser>> GetUsersByIdsAsync(List<string> userIds)
        {
            return await _context.Users
                .AsNoTracking()
                .Where(u => userIds.Contains(u.Id) && !u.IsDeleted && u.IsActive)
                .ToListAsync();
        }
    }


}