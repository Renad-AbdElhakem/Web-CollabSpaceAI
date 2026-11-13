using CollabSpaceAI.Application.DTOs.Projects;
using CollabSpaceAI.Application.DTOs.Teams;
using CollabSpaceAI.Application.Interfaces;
using CollabSpaceAI.Domain.Entities.Projects;
using CollabSpaceAI.Domain.Enums;
using CollabSpaceAI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CollabSpaceAI.Infrastructure.Services
{
    public class ProjectService : IProjectService
    {
        private readonly CollabSpaceAIDbContext _context;

        public ProjectService(CollabSpaceAIDbContext context)
        {
            _context = context;
        }

        public async Task<ProjectResponseDto> CreateProjectAsync(CreateProjectDto dto, string currentUserId)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new ArgumentException("Project name is required.");
            }

            if (dto.Deadline < dto.StartDate)
            {
                throw new ArgumentException("Project deadline cannot be earlier than start date.");
            }

            var trimmedName = dto.Name.Trim();
            var exists = await _context.Projects.AnyAsync(p => p.Name.ToLower() == trimmedName.ToLower() && !p.IsDeleted);
            if (exists)
            {
                throw new ArgumentException($"A project with the name '{trimmedName}' already exists.");
            }

            var project = new Project
            {
                Name = trimmedName,
                Description = dto.Description?.Trim(),
                Status = dto.Status,
                Priority = dto.Priority,
                StartDate = dto.StartDate,
                Deadline = dto.Deadline,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = currentUserId,
                IsDeleted = false
            };

            await _context.Projects.AddAsync(project);
            await _context.SaveChangesAsync();

            return MapToResponseDto(project, 0, 0, 0);
        }

        public async Task<ProjectResponseDto> UpdateProjectAsync(int projectId, UpdateProjectDto dto, string currentUserId)
        {
            var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == projectId && !p.IsDeleted);
            if (project == null)
            {
                throw new KeyNotFoundException($"Project with ID {projectId} was not found.");
            }

            if (dto.Deadline < dto.StartDate)
            {
                throw new ArgumentException("Project deadline cannot be earlier than start date.");
            }

            var trimmedName = dto.Name.Trim();
            var duplicate = await _context.Projects.AnyAsync(p => p.Id != projectId && p.Name.ToLower() == trimmedName.ToLower() && !p.IsDeleted);
            if (duplicate)
            {
                throw new ArgumentException($"Another project with the name '{trimmedName}' already exists.");
            }

            project.Name = trimmedName;
            project.Description = dto.Description?.Trim();
            project.Status = dto.Status;
            project.Priority = dto.Priority;
            project.StartDate = dto.StartDate;
            project.Deadline = dto.Deadline;
            project.UpdatedAt = DateTime.UtcNow;
            project.UpdatedBy = currentUserId;

            await _context.SaveChangesAsync();

            var teamsCount = await _context.ProjectTeams.CountAsync(pt => pt.ProjectId == projectId);
            var tasksCount = await _context.TaskItems.CountAsync(ti => ti.ProjectId == projectId && !ti.IsDeleted);
            var filesCount = await _context.ProjectFiles.CountAsync(pf => pf.ProjectId == projectId);

            return MapToResponseDto(project, teamsCount, tasksCount, filesCount);
        }

        public async Task DeleteProjectAsync(int projectId, string currentUserId)
        {
            var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == projectId && !p.IsDeleted);
            if (project == null)
            {
                throw new KeyNotFoundException($"Project with ID {projectId} was not found.");
            }

            project.IsDeleted = true;
            project.DeletedAt = DateTime.UtcNow;
            project.DeletedBy = currentUserId;

            await _context.SaveChangesAsync();
        }

        public async Task<ProjectResponseDto> GetProjectByIdAsync(int projectId)
        {
            var project = await _context.Projects
                .Include(p => p.ProjectTeams)
                .Include(p => p.TaskItems)
                .Include(p => p.Files)
                .FirstOrDefaultAsync(p => p.Id == projectId && !p.IsDeleted);

            if (project == null)
            {
                throw new KeyNotFoundException($"Project with ID {projectId} was not found.");
            }

            return MapToResponseDto(
                project,
                project.ProjectTeams.Count,
                project.TaskItems.Count(t => !t.IsDeleted),
                project.Files.Count);
        }

        public async Task<List<ProjectResponseDto>> GetAllProjectsAsync(ProjectFilterDto? filter = null)
        {
            var query = _context.Projects.Where(p => !p.IsDeleted);

            if (filter != null)
            {
                if (!string.IsNullOrWhiteSpace(filter.Search))
                {
                    var search = filter.Search.Trim().ToLower();
                    query = query.Where(p => p.Name.ToLower().Contains(search) || (p.Description != null && p.Description.ToLower().Contains(search)));
                }

                if (filter.Status.HasValue)
                {
                    query = query.Where(p => p.Status == filter.Status.Value);
                }

                if (filter.Priority.HasValue)
                {
                    query = query.Where(p => p.Priority == filter.Priority.Value);
                }

                if (filter.FromDate.HasValue)
                {
                    query = query.Where(p => p.StartDate >= filter.FromDate.Value);
                }

                if (filter.ToDate.HasValue)
                {
                    query = query.Where(p => p.Deadline <= filter.ToDate.Value);
                }
            }

            var projects = await query
                .Select(p => new ProjectResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Status = p.Status,
                    Priority = p.Priority,
                    StartDate = p.StartDate,
                    Deadline = p.Deadline,
                    CreatedAt = p.CreatedAt,
                    TeamsCount = p.ProjectTeams.Count,
                    TasksCount = p.TaskItems.Count(t => !t.IsDeleted),
                    FilesCount = p.Files.Count
                })
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return projects;
        }

        public async Task AssignTeamsToProjectAsync(int projectId, List<int> teamIds, string currentUserId)
        {
            var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == projectId && !p.IsDeleted);
            if (project == null)
            {
                throw new KeyNotFoundException($"Project with ID {projectId} was not found.");
            }

            if (teamIds == null || teamIds.Count == 0)
            {
                throw new ArgumentException("At least one valid team ID must be specified.");
            }

            var distinctTeamIds = teamIds.Distinct().ToList();

            var existingTeams = await _context.Teams
                .Where(t => distinctTeamIds.Contains(t.Id) && !t.IsDeleted)
                .Select(t => t.Id)
                .ToListAsync();

            var missingTeams = distinctTeamIds.Except(existingTeams).ToList();
            if (missingTeams.Any())
            {
                throw new KeyNotFoundException($"Teams with IDs [{string.Join(", ", missingTeams)}] were not found or are deleted.");
            }

            var alreadyAssignedTeamIds = await _context.ProjectTeams
                .Where(pt => pt.ProjectId == projectId && distinctTeamIds.Contains(pt.TeamId))
                .Select(pt => pt.TeamId)
                .ToListAsync();

            var newTeamIds = distinctTeamIds.Except(alreadyAssignedTeamIds).ToList();

            foreach (var teamId in newTeamIds)
            {
                await _context.ProjectTeams.AddAsync(new ProjectTeam
                {
                    ProjectId = projectId,
                    TeamId = teamId
                });
            }

            await _context.SaveChangesAsync();
        }

        public async Task RemoveTeamFromProjectAsync(int projectId, int teamId, string currentUserId)
        {
            var projectTeam = await _context.ProjectTeams
                .FirstOrDefaultAsync(pt => pt.ProjectId == projectId && pt.TeamId == teamId);

            if (projectTeam == null)
            {
                throw new KeyNotFoundException($"Team with ID {teamId} is not assigned to Project with ID {projectId}.");
            }

            _context.ProjectTeams.Remove(projectTeam);
            await _context.SaveChangesAsync();
        }

        public async Task<List<TeamResponseDto>> GetProjectTeamsAsync(int projectId)
        {
            var projectExists = await _context.Projects.AnyAsync(p => p.Id == projectId && !p.IsDeleted);
            if (!projectExists)
            {
                throw new KeyNotFoundException($"Project with ID {projectId} was not found.");
            }

            var teams = await _context.ProjectTeams
                .Where(pt => pt.ProjectId == projectId)
                .Include(pt => pt.Team)
                    .ThenInclude(t => t.TeamMembers)
                .Where(pt => !pt.Team.IsDeleted)
                .Select(pt => new TeamResponseDto
                {
                    Id = pt.Team.Id,
                    Name = pt.Team.Name,
                    Description = pt.Team.Description,
                    CreatedAt = pt.Team.CreatedAt,
                    MembersCount = pt.Team.TeamMembers.Count
                })
                .ToListAsync();

            return teams;
        }

        public async Task<ProjectOverviewDto> GetProjectOverviewAsync(int projectId)
        {
            var project = await _context.Projects
                .Include(p => p.ProjectTeams)
                    .ThenInclude(pt => pt.Team)
                        .ThenInclude(t => t.TeamMembers)
                .Include(p => p.TaskItems)
                    .ThenInclude(t => t.AssignedTo)
                .Include(p => p.TaskItems)
                    .ThenInclude(t => t.Team)
                .Include(p => p.Files)
                    .ThenInclude(f => f.UploadedBy)
                .Include(p => p.Meetings)
                .FirstOrDefaultAsync(p => p.Id == projectId && !p.IsDeleted);

            if (project == null)
            {
                throw new KeyNotFoundException($"Project with ID {projectId} was not found.");
            }

            var activeTasks = project.TaskItems.Where(t => !t.IsDeleted).ToList();
            var totalTasks = activeTasks.Count;
            var completedTasks = activeTasks.Count(t => t.Status == Task_Status.Completed);
            var inProgressTasks = activeTasks.Count(t => t.Status == Task_Status.InProgress);
            var pendingTasks = activeTasks.Count(t => t.Status == Task_Status.Pending);
            var inReviewTasks = activeTasks.Count(t => t.Status == Task_Status.InReview);

            var completionPercentage = totalTasks > 0
                ? Math.Round((completedTasks * 100.0) / totalTasks, 2)
                : 0.0;

            return new ProjectOverviewDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                Status = project.Status,
                Priority = project.Priority,
                StartDate = project.StartDate,
                Deadline = project.Deadline,
                CreatedAt = project.CreatedAt,
                CompletionPercentage = completionPercentage,

                TasksSummary = new ProjectTasksSummaryDto
                {
                    TotalTasks = totalTasks,
                    CompletedTasks = completedTasks,
                    InProgressTasks = inProgressTasks,
                    PendingTasks = pendingTasks,
                    InReviewTasks = inReviewTasks
                },

                Tasks = activeTasks.Select(t => new ProjectTaskOverviewDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Description = t.Description,
                    Status = t.Status,
                    Priority = t.Priority,
                    StartDate = t.StartDate,
                    EndDate = t.EndDate,
                    AssignedToId = t.AssignedToId,
                    AssignedToName = t.AssignedTo?.UserName,
                    TeamId = t.TeamId,
                    TeamName = t.Team?.Name
                }).ToList(),

                Teams = project.ProjectTeams
                    .Where(pt => !pt.Team.IsDeleted)
                    .Select(pt => new ProjectTeamOverviewDto
                    {
                        TeamId = pt.Team.Id,
                        TeamName = pt.Team.Name,
                        Description = pt.Team.Description,
                        MembersCount = pt.Team.TeamMembers.Count
                    }).ToList(),

                Files = project.Files.Select(f => new ProjectFileOverviewDto
                {
                    Id = f.Id,
                    Name = f.Name,
                    Path = f.Path,
                    Size = f.Size,
                    UploadedById = f.UploadedById,
                    UploadedByName = f.UploadedBy?.UserName
                }).ToList(),

                Meetings = project.Meetings
                    .Where(m => !m.IsDeleted)
                    .OrderBy(m => m.Date)
                    .Select(m => new ProjectMeetingOverviewDto
                    {
                        Id = m.Id,
                        Title = m.Title,
                        Date = m.Date,
                        StartTime = m.StartTime,
                        EndTime = m.EndTime,
                        Status = m.Status,
                        MeetingLink = m.MeetingLink
                    }).ToList()
            };
        }

        private static ProjectResponseDto MapToResponseDto(Project project, int teamsCount, int tasksCount, int filesCount)
        {
            return new ProjectResponseDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                Status = project.Status,
                Priority = project.Priority,
                StartDate = project.StartDate,
                Deadline = project.Deadline,
                CreatedAt = project.CreatedAt,
                TeamsCount = teamsCount,
                TasksCount = tasksCount,
                FilesCount = filesCount
            };
        }
    }
}
