using CollabSpaceAI.Application.Interfaces.Repositories;
using CollabSpaceAI.Domain.Entities.Meetings;
using CollabSpaceAI.Infrastructure.Data;

namespace CollabSpaceAI.Infrastructure.Repositories
{
    public class MeetingRepository : IMeetingRepository
    {
        private readonly CollabSpaceAIDbContext _context;

        public MeetingRepository(CollabSpaceAIDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Meeting meeting)
        {
            await _context.Meetings.AddAsync(meeting);
        }
    }
}