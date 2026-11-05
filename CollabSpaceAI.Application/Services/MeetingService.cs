using CollabSpaceAI.Application.DTOs.Meetings;
using CollabSpaceAI.Application.Interfaces;
using CollabSpaceAI.Application.Interfaces.Repositories;
using CollabSpaceAI.Application.Interfaces.Services;
using CollabSpaceAI.Domain.Entities.Meetings;
using CollabSpaceAI.Domain.Enums;

namespace CollabSpaceAI.Application.Services
{
    public class MeetingService : IMeetingService
    {
        private readonly IMeetingRepository _meetingRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IProjectRepository _projectRepository;
        private readonly IUserRepository _userRepository;

        public MeetingService(
                            IMeetingRepository meetingRepository,
                            IProjectRepository projectRepository,
                            IUserRepository userRepository,
                            IUnitOfWork unitOfWork)
        {
            _meetingRepository = meetingRepository;
            _projectRepository = projectRepository;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<int> CreateMeetingAsync(
            CreateMeetingDto dto,
            string currentUserId,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                throw new ArgumentException(
                    "Meeting title is required.");
            }

            if (dto.EndTime <= dto.StartTime)
            {
                throw new ArgumentException(
                    "End time must be after start time.");
            }

            bool projectExists = await _projectRepository.ExistsAsync(
                                    dto.ProjectId,
                                    cancellationToken);

            if (!projectExists)
            {
                throw new KeyNotFoundException(
                    "Project not found.");
            }

            var user = await _userRepository.GetByIdAsync(
                                        currentUserId,
                                        cancellationToken);

            if (user == null)
            {
                throw new UnauthorizedAccessException(
                    "User not found or inactive.");
            }

            if (user.Role != UserRole.Admin &&
                user.Role != UserRole.ProjectManager)
            {
                throw new UnauthorizedAccessException(
                    "You do not have permission to schedule meetings.");
            }

            var meeting = new Meeting
            {
                Title = dto.Title,
                Description = dto.Description,
                Date = dto.Date,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                MeetingLink = dto.MeetingLink,
                ProjectId = dto.ProjectId,
                CreatedByUserId = currentUserId
            };

            await _meetingRepository.AddAsync(meeting);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return meeting.Id;
        }
    }
}