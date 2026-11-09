using CollabSpaceAI.Application.Interfaces;
using CollabSpaceAI.Infrastructure.Data;

namespace CollabSpaceAI.Infrastructure.Services
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CollabSpaceAIDbContext _context;

        public UnitOfWork(CollabSpaceAIDbContext context)
        {
            _context = context;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}