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



        public async Task<Meeting?> GetMeetingForUserAsync(
            int meetingId,
            string currentUserId,
            bool isAdmin)
        {
            var query = _context.Set<Meeting>()
                .AsNoTracking()
                .Where(m => !m.IsDeleted && !m.Project.IsDeleted);

            if (!isAdmin)
            {
                query = query.Where(m =>
                    m.Project.ProjectTeams.Any(pt =>
                        pt.Team.TeamMembers.Any(tm =>
                            tm.UserId == currentUserId)));
            }

            return await query.FirstOrDefaultAsync(m => m.Id == meetingId);
        }

        public async Task<List<Meeting>> GetProjectMeetingsForUserAsync(
            int projectId,
            string currentUserId,
            bool isAdmin)
        {
            var query = _context.Set<Meeting>()
                .AsNoTracking()
                .Where(m =>
                    !m.IsDeleted &&
                    !m.Project.IsDeleted &&
                    m.ProjectId == projectId);

            if (!isAdmin)
            {
                query = query.Where(m =>
                    m.Project.ProjectTeams.Any(pt =>
                        pt.Team.TeamMembers.Any(tm =>
                            tm.UserId == currentUserId)));
            }

            return await query
                .OrderBy(m => m.Date)
                .ThenBy(m => m.StartTime)
                .ToListAsync();
        }



        public async Task<MeetingSummary?> GetSummaryByMeetingIdAsync(int meetingId)
        {
            return await _context.Set<MeetingSummary>()
                .FirstOrDefaultAsync(s => s.MeetingId == meetingId);
        }

    }
}