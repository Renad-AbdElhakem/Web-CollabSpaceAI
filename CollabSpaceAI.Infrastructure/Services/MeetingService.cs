using CollabSpaceAI.Application.DTOs.Meetings;
using CollabSpaceAI.Application.Interfaces;
using CollabSpaceAI.Domain.Entities.Meetings;
using CollabSpaceAI.Domain.Enums;

namespace CollabSpaceAI.Infrastructure.Services
{
    public class MeetingService : IMeetingService
    {
        private readonly IMeetingRepository _meetingRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IProjectRepository _projectRepository;
        private readonly IUserRepository _userRepository;

        public MeetingService(IMeetingRepository meetingRepository, IProjectRepository projectRepository,
                              IUserRepository userRepository, IUnitOfWork unitOfWork)
        {
            _meetingRepository = meetingRepository;
            _projectRepository = projectRepository;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<int> CreateMeetingAsync(CreateMeetingDto dto, string currentUserId)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                throw new ArgumentException("Meeting title is required.");
            }

            if (dto.EndTime <= dto.StartTime)
            {
                throw new ArgumentException("End time must be after start time.");
            }

            bool projectExists = await _projectRepository.ExistsAsync(dto.ProjectId);

            if (!projectExists)
            {
                throw new KeyNotFoundException("Project not found.");
            }

            var user = await _userRepository.GetByIdAsync(currentUserId);

            if (user == null)
            {
                throw new UnauthorizedAccessException("User not found or inactive.");
            }

            if (user.Role != UserRole.Admin &&
                user.Role != UserRole.ProjectManager)
            {
                throw new UnauthorizedAccessException("You do not have permission to schedule meetings.");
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

            await _unitOfWork.SaveChangesAsync();

            return meeting.Id;
        }

        public async Task<bool> InviteParticipantsAsync(int meetingId,InviteMeetingParticipantsDto dto,string currentUserId)
        {

            if (dto == null || dto.UserIds == null || dto.UserIds.Count == 0)
            {
                throw new ArgumentException("At least one participant is required.");
            }

            if (dto.UserIds.Any(string.IsNullOrWhiteSpace))
            {
                throw new ArgumentException("Invalid user ID.");
            }


            var meeting = await _meetingRepository.GetByIdAsync(meetingId);

            if (meeting == null)
            {
                throw new KeyNotFoundException("Meeting not found.");
            }


            if (meeting.Status == MeetingStatus.Cancelled)
            {
                throw new InvalidOperationException("Cannot invite participants to a cancelled meeting.");
            }

            if (meeting.Status == MeetingStatus.Completed)
            {
                throw new InvalidOperationException("Cannot invite participants to a completed meeting.");
            }


            var meetingEndDateTime = meeting.Date.ToDateTime(meeting.EndTime);

            if (meetingEndDateTime <= DateTime.UtcNow)
            {
                throw new InvalidOperationException("Cannot invite participants to a meeting that has already ended.");
            }


            var user = await _userRepository.GetByIdAsync(currentUserId);

            if (user == null)
            {
                throw new UnauthorizedAccessException("User not found or inactive.");
            }


            if (user.Role != UserRole.Admin &&
                user.Role != UserRole.ProjectManager)
            {
                throw new UnauthorizedAccessException("You do not have permission to invite participants.");
            }





            var existingParticipantUserIds = await _meetingRepository.GetExistingParticipantUserIdsAsync(meetingId);


            var newParticipantUserIds = dto.UserIds
                .Except(existingParticipantUserIds)
                .ToList();

            if (newParticipantUserIds.Count == 0)
            {
                return false;
            }


            var validUsers = await _userRepository.GetUsersByIdsAsync(newParticipantUserIds);

            var validUserIds = validUsers
                .Select(u => u.Id)
                .ToHashSet();

            if (newParticipantUserIds.Any(id => !validUserIds.Contains(id)))
            {
                throw new ArgumentException("One or more invited users do not exist or are inactive.");
            }


            var participants = newParticipantUserIds
                .Select(userId => new MeetingParticipant
                {
                    MeetingId = meetingId,
                    UserId = userId
                })
                .ToList();


            await _meetingRepository.AddParticipantsAsync(participants);


            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task CancelMeetingAsync(int meetingId, string currentUserId)
        {
            var meeting = await _meetingRepository.GetByIdAsync(meetingId);
            if (meeting == null)
            {
                throw new KeyNotFoundException("Meeting not found.");
            }

            if (meeting.Status == MeetingStatus.Cancelled ||
                meeting.Status == MeetingStatus.Completed)
            {
                throw new InvalidOperationException(
                    "Cannot cancel a cancelled or completed meeting.");
            }

            var meetingEndDateTime = meeting.Date.ToDateTime(meeting.EndTime);

            if (meetingEndDateTime <= DateTime.UtcNow)
            {
                throw new InvalidOperationException("Cannot cancel a meeting that has already ended.");
            }

            var user = await _userRepository.GetByIdAsync(currentUserId);
            if (user == null)
            {
                throw new UnauthorizedAccessException("User not found or inactive.");
            }
            if (user.Role != UserRole.Admin &&
                meeting.CreatedByUserId != currentUserId)
            {
                throw new UnauthorizedAccessException("Only the meeting creator or an admin can cancel this meeting.");
            }
            meeting.Status = MeetingStatus.Cancelled;

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task RescheduleMeetingAsync(int meetingId, RescheduleMeetingDto dto, string currentUserId)
        {
            var meeting = await _meetingRepository.GetByIdAsync(meetingId);
            if (meeting == null)
            {
                throw new KeyNotFoundException("Meeting not found.");
            }
            if (meeting.Status == MeetingStatus.Cancelled ||
                meeting.Status == MeetingStatus.Completed)
            {
                throw new InvalidOperationException(
                    "Cannot reschedule a cancelled or completed meeting.");
            }
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }
            var meetingEndDateTime = meeting.Date.ToDateTime(meeting.EndTime);
            if (meetingEndDateTime <= DateTime.UtcNow)
            {
                throw new InvalidOperationException("Cannot reschedule a meeting that has already ended.");
            }
            var newMeetingStartDateTime = dto.Date.ToDateTime(dto.StartTime);

            if (newMeetingStartDateTime <= DateTime.UtcNow)
            {
                throw new ArgumentException("New meeting date and time must be in the future.");
            }

            var user = await _userRepository.GetByIdAsync(currentUserId);
            if (user == null)
            {
                throw new UnauthorizedAccessException("User not found or inactive.");
            }
            if (user.Role != UserRole.Admin &&
                meeting.CreatedByUserId != currentUserId)
            {
                throw new UnauthorizedAccessException("Only the meeting creator or an admin can reschedule this meeting.");
            }
            if (dto.EndTime <= dto.StartTime)
            {
                throw new ArgumentException("End time must be after start time.");
            }
            meeting.Date = dto.Date;
            meeting.StartTime = dto.StartTime;
            meeting.EndTime = dto.EndTime;
            meeting.Status = MeetingStatus.Rescheduled;
            await _unitOfWork.SaveChangesAsync();
        }


        public async Task UpdateMeetingStatusAsync(int meetingId,MeetingStatus status,string currentUserId)
        {
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                throw new UnauthorizedAccessException(
                    "User is not authenticated.");
            }

            if (meetingId <= 0)
            {
                throw new ArgumentException(
                    "Invalid meeting ID.");
            }

            if (status != MeetingStatus.OnGoing &&
                status != MeetingStatus.Completed)
            {
                throw new ArgumentException(
                    "Only OnGoing or Completed status is allowed.");
            }

            var meeting = await _meetingRepository
                .GetByIdAsync(meetingId);

            if (meeting == null)
            {
                throw new KeyNotFoundException(
                    "Meeting not found.");
            }

            if (meeting.CreatedByUserId != currentUserId)
            {
                throw new UnauthorizedAccessException(
                    "Only the meeting creator can update its status.");
            }

            if (meeting.Status == MeetingStatus.Cancelled)
            {
                throw new InvalidOperationException(
                    "Cancelled meetings cannot be updated.");
            }

            if (meeting.Status == MeetingStatus.Completed)
            {
                throw new InvalidOperationException(
                    "Completed meetings cannot be updated.");
            }

            if (status == MeetingStatus.Completed &&
                meeting.Status != MeetingStatus.OnGoing)
            {
                throw new InvalidOperationException(
                    "Meeting must be ongoing before completion.");
            }

            meeting.Status = status;

            await _unitOfWork.SaveChangesAsync();
        }


        public async Task<MeetingResponseDto?> GetMeetingByIdAsync(
            int meetingId,
            string currentUserId)
        {
            var user = await _userRepository.GetByIdAsync(currentUserId);

            if (user == null || !user.IsActive || user.IsDeleted)
            {
                throw new UnauthorizedAccessException(
                    "User not found or inactive.");
            }

            bool isAdmin = user.Role == UserRole.Admin;

            var meeting = await _meetingRepository
                .GetMeetingForUserAsync(
                    meetingId, currentUserId, isAdmin);

            if (meeting == null)
            {
                return null;
            }

            return MapMeeting(meeting);
        }

        public async Task<IEnumerable<MeetingResponseDto>>
            GetProjectMeetingsAsync(
                int projectId,
                string currentUserId)
        {
            var user = await _userRepository.GetByIdAsync(currentUserId);

            if (user == null || !user.IsActive || user.IsDeleted)
            {
                throw new UnauthorizedAccessException(
                    "User not found or inactive.");
            }

            bool isAdmin = user.Role == UserRole.Admin;

            var meetings = await _meetingRepository
                .GetProjectMeetingsForUserAsync(
                    projectId, currentUserId, isAdmin);

            return meetings.Select(MapMeeting).ToList();
        }

        private static MeetingResponseDto MapMeeting(Meeting meeting)
        {
            return new MeetingResponseDto
            {
                Id = meeting.Id,
                Title = meeting.Title,
                Description = meeting.Description,
                Date = meeting.Date,
                StartTime = meeting.StartTime,
                EndTime = meeting.EndTime,
                Status = meeting.Status,
                MeetingLink = meeting.MeetingLink,
                Notes = meeting.Notes,
                ProjectId = meeting.ProjectId,
                CreatedByUserId = meeting.CreatedByUserId
            };
        }


    }
}