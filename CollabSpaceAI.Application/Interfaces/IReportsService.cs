
using CollabSpaceAI.Application.DTOs.Reports;

namespace CollabSpaceAI.Application.Interfaces
{
    public interface IReportsService
    {
        Task<List<TeamProductivityDto>>
            GetTeamProductivityAsync(string currentUserId);

        Task<List<MemberProductivityDto>> GetMemberProductivityAsync(string currentUserId);
    }
}
