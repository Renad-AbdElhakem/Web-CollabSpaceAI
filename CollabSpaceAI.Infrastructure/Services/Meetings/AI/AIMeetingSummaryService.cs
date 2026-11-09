using CollabSpaceAI.Application.DTOs.Meetings;
using CollabSpaceAI.Application.Interfaces;
using CollabSpaceAI.Application.Interfaces.Meetings.AI;
using CollabSpaceAI.Domain.Entities.Meetings;
using CollabSpaceAI.Domain.Enums;

namespace CollabSpaceAI.Infrastructure.Services.Meetings.AI
{
    public class AIMeetingSummaryService : IAIMeetingSummaryService
    {
        private readonly IMeetingRepository _meetingRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAIService _aiService;

        public AIMeetingSummaryService(
            IMeetingRepository meetingRepository,
            IUserRepository userRepository,
            IUnitOfWork unitOfWork,
            IAIService aiService)
        {
            _meetingRepository = meetingRepository;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _aiService = aiService;
        }

        public async Task<MeetingSummaryResponseDto> GenerateSummaryAsync(int meetingId,GenerateMeetingSummaryDto dto,string currentUserId)
        {

            if (dto == null || string.IsNullOrWhiteSpace(dto.Notes))
            {
                throw new ArgumentException("Meeting notes are required.");
            }


            var meeting = await _meetingRepository.GetByIdAsync(meetingId);

            if (meeting == null)
            {
                throw new KeyNotFoundException("Meeting not found.");
            }


            var user = await _userRepository.GetByIdAsync(currentUserId);

            if (user == null || !user.IsActive || user.IsDeleted)
            {
                throw new UnauthorizedAccessException("User not found or inactive.");
            }


            if (user.Role != UserRole.Admin && meeting.CreatedByUserId != currentUserId)
            {
                throw new UnauthorizedAccessException("Only the meeting creator or an admin can generate a summary.");
            }


            var aiResult = await _aiService.GenerateMeetingSummaryAsync(dto.Notes);


            var summary = new MeetingSummary
            {
                MeetingId = meetingId,
                Summary = aiResult.Summary,
                Decisions = aiResult.Decisions,
                NextSteps = aiResult.NextSteps,
                Risks = aiResult.Risks,
                ActionItems = aiResult.ActionItems
            };


            await _meetingRepository.AddMeetingSummaryAsync(summary);
            await _unitOfWork.SaveChangesAsync();


            return new MeetingSummaryResponseDto
            {
                Id = summary.Id,
                Summary = summary.Summary,
                Decisions = summary.Decisions,
                NextSteps = summary.NextSteps,
                Risks = summary.Risks,
                ActionItems = summary.ActionItems,
                CreatedAt = summary.CreateAt
            };
        }
    }
}
