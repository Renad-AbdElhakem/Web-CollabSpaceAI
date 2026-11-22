
using System.Text;
using CollabSpaceAI.Application.DTOs.AI;
using CollabSpaceAI.Application.Interfaces;
using CollabSpaceAI.Domain.Enums;

namespace CollabSpaceAI.Infrastructure.Services
{
    public class AskAIService : IAskAIService
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IAIService _aiService;
        private readonly IUserRepository _userRepository;

        public AskAIService(IProjectRepository projectRepository,IAIService aiService,IUserRepository userRepository)

        public AskAIService(
            IProjectRepository projectRepository,
            IAIService aiService,
            IUserRepository userRepository)
        {
            _projectRepository = projectRepository;
            _aiService = aiService;
            _userRepository = userRepository;
        }


        public async Task<AskAIResponseDto> AskAsync(
            AskAIRequestDto dto,
            string currentUserId)
        {
            if (dto == null ||
                dto.ProjectId <= 0 ||
                string.IsNullOrWhiteSpace(dto.Question))
            {
                throw new ArgumentException(
                    "Valid project ID and question are required.");
            }

            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                throw new UnauthorizedAccessException(
                    "User is not authenticated.");
            }

            var project = await _projectRepository
                .GetProjectWithTasksAsync(dto.ProjectId);

            if (project == null)
            {
                throw new KeyNotFoundException(
                    "Project not found.");
            }

            var user = await _userRepository
                .GetByIdAsync(currentUserId);



            var user = await _userRepository.GetByIdAsync(currentUserId);
            if (user == null || !user.IsActive || user.IsDeleted)
            {
                throw new UnauthorizedAccessException("User not found or inactive.");
            }
            bool isAdmin = user.Role == UserRole.Admin;
            if (user == null || !user.IsActive || user.IsDeleted)
            {
                throw new UnauthorizedAccessException(
                    "User not found or inactive.");
            }

            bool isProjectMember = project.ProjectTeams
                .Any(pt => pt.Team.TeamMembers
                    .Any(tm => tm.UserId == currentUserId));

            if (!isAdmin && !isProjectMember)
            bool isAdmin = user.Role == UserRole.Admin;

            if (!isAdmin && !isProjectMember)
            {
                throw new UnauthorizedAccessException(
                    "You do not have permission to access this project.");
            }

            var contextBuilder = new StringBuilder();

            contextBuilder.AppendLine(
                $"Project: {project.Name}");

            contextBuilder.AppendLine(
                $"Description: {project.Description ?? "N/A"}");

            contextBuilder.AppendLine(
                $"Status: {project.Status}");

            contextBuilder.AppendLine(
                $"Priority: {project.Priority}");

            contextBuilder.AppendLine(
                $"Deadline: {project.Deadline:yyyy-MM-dd}");

            contextBuilder.AppendLine(
                $"Current UTC date: {DateTime.UtcNow:yyyy-MM-dd}");

            contextBuilder.AppendLine("Tasks:");

            var now = DateTime.UtcNow;

            foreach (var task in project.TaskItems
                .Where(t => !t.IsDeleted))
            {
                bool isOverdue =
                    task.Status != Task_Status.Completed &&
                    task.EndDate < now;

                contextBuilder.AppendLine(
                    $"- Task: {task.Name}");

                contextBuilder.AppendLine(
                    $"  Description: {task.Description ?? "N/A"}");

                contextBuilder.AppendLine(
                    $"  Status: {task.Status}");

                contextBuilder.AppendLine(
                    $"  Priority: {task.Priority}");

                contextBuilder.AppendLine(
                    $"  Deadline: {task.EndDate:yyyy-MM-dd}");

                contextBuilder.AppendLine($"  Assigned To: {task.AssignedTo?.UserName ?? "Unassigned"}");
                contextBuilder.AppendLine(
                    $"  Assigned To: {task.AssignedTo?.UserName ?? "Unassigned"}");

                contextBuilder.AppendLine(
                    $"  Is Overdue: {isOverdue}");
            }

            string answer = await _aiService
                .AskProjectQuestionAsync(
                    dto.Question,
                    contextBuilder.ToString());

            return new AskAIResponseDto
            {
                ProjectId = dto.ProjectId,
                Question = dto.Question,
                Answer = answer
            };
        }
    }
}
