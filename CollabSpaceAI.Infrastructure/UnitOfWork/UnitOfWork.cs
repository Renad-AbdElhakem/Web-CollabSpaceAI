
using CollabSpaceAI.Application.Interfaces;
using CollabSpaceAI.Infrastructure.Data;

namespace CollabSpaceAI.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CollabSpaceAIDbContext _context;

        public UnitOfWork(CollabSpaceAIDbContext context)
        {
            _context = context;
        }

        public async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}