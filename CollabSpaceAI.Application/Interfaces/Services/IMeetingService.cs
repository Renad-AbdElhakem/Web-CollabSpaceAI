using CollabSpaceAI.Application.DTOs.Meetings;

namespace CollabSpaceAI.Application.Interfaces.Services
{
    public interface IMeetingService
    {
        Task<int> CreateMeetingAsync(
            CreateMeetingDto dto,
            string currentUserId,
            CancellationToken cancellationToken = default);
    }
}