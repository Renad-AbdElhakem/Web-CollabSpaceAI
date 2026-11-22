using CollabSpaceAI.Application.Interfaces;
using CollabSpaceAI.Domain.Entities.Meetings;
using CollabSpaceAI.Infrastructure.Data;

namespace CollabSpaceAI.Infrastructure.Services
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

        public async Task<Meeting?> GetByIdAsync(int meetingId)
        {
            return await _context.Meetings
                .Include(m => m.Participants)
                .FirstOrDefaultAsync(m => m.Id == meetingId && !m.IsDeleted);
        }

        public async Task AddParticipantsAsync(List<MeetingParticipant> participants)
        {
            await _context.MeetingParticipants.AddRangeAsync(participants);
        }

        public async Task<List<string>> GetExistingParticipantUserIdsAsync(int meetingId)
        {
            return await _context.MeetingParticipants
                .Where(p => p.MeetingId == meetingId)
                .Select(p => p.UserId)
                .ToListAsync();
        }

        public async Task AddMeetingSummaryAsync(MeetingSummary summary)
        {
            await _context.Set<MeetingSummary>().AddAsync(summary);
        }


        public async Task<MeetingSummary?> GetSummaryByMeetingIdAsync(int meetingId)
        {
            return await _context.Set<MeetingSummary>()
                .FirstOrDefaultAsync(s => s.MeetingId == meetingId);
        }

    }
}