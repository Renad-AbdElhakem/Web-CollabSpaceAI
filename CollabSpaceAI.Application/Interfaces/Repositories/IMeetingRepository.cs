
using CollabSpaceAI.Domain.Entities.Meetings;

namespace CollabSpaceAI.Application.Interfaces.Repositories
{
    public interface IMeetingRepository
    {
        Task AddAsync(Meeting meeting);
    }
}