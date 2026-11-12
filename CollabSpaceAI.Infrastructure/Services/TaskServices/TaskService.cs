using AutoMapper;
using CollabSpaceAI.Application.DTOs.TaskDtos;
using CollabSpaceAI.Application.Interfaces.TaskService;
using CollabSpaceAI.Domain.Entities.File;
using CollabSpaceAI.Domain.Entities.Projects;
using CollabSpaceAI.Domain.Enums;
using CollabSpaceAI.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
using System;
using System.Collections.Generic;
using System.Formats.Tar;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollabSpaceAI.Infrastructure.Services.TaskServices
{
    public class TaskService : ITaskService
    {
        private readonly CollabSpaceAIDbContext _dbContext;
        private readonly IMapper _mapper;

        public TaskService(CollabSpaceAIDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<GeneralResponse<int?>> CreateTaskAsync(int projectId, CreateTaskItemDto dto)
        {
            var project = await _dbContext.Projects.FirstOrDefaultAsync(p => p.Id == projectId);

            if (project == null)
                return GeneralResponse<int?>.Fail(new List<string> { $"project with id {projectId} not found" });

            var taskItem = _mapper.Map<TaskItem>(dto);
            taskItem.ProjectId = projectId;
            taskItem.Status = Task_Status.Pending;

            SaveTaskFilesResults taskFilesResults = new();

            if (dto.TaskFiles != null && dto.TaskFiles.Any())
            {
                taskFilesResults = await UploadedTaskFiles(dto.TaskFiles);

                if (taskFilesResults.FailedTaskFiles.Count() == dto.TaskFiles.Count())
                    return GeneralResponse<int?>.Fail(new List<string> { $" All files uploaded are empty" });
            }

            taskItem.Files = taskFilesResults.UploadedtaskFiles;

            await _dbContext.TaskItems.AddAsync(taskItem);
            await _dbContext.SaveChangesAsync();

            if (taskFilesResults.FailedTaskFiles.Any())
                return GeneralResponse<int?>.Success(taskItem.Id, taskFilesResults.FailedTaskFiles);

            return GeneralResponse<int?>.Success(taskItem.Id, new List<string> { $"Task uploaded successfully." }); ;

        }
        public async Task<GeneralResponse<int?>> AddNewFileTaskAsync(int taskItemId, List<IFormFile> files)
        {
            var taskItem = await _dbContext.TaskItems.FirstOrDefaultAsync(t => t.Id == taskItemId);
            if (taskItem is null)
                return GeneralResponse<int?>.Fail(new List<string> { $"TaskItem with id {taskItemId} not found" });

            var saveFiles = await UploadedTaskFiles(files);

            if (saveFiles.FailedTaskFiles.Count() == files.Count())
                return GeneralResponse<int?>.Fail(new List<string> { $" All files uploaded are empty" });

            foreach (var file in saveFiles.UploadedtaskFiles)
                taskItem.Files.Add(file);

            _dbContext.TaskItems.Update(taskItem);
            await _dbContext.SaveChangesAsync();

            if (saveFiles.FailedTaskFiles.Any())
                return GeneralResponse<int?>.Success(taskItem.Id, saveFiles.FailedTaskFiles);
           
            return GeneralResponse<int?>.Success(taskItem.Id, new List<string> { $"Task uploaded successfully." }); ;
        }

        private async Task<SaveTaskFilesResults> UploadedTaskFiles(List<IFormFile> files)
        {
            var tasksFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "TasksFolder");
            Directory.CreateDirectory(tasksFolderPath);

            List<string> failedFiles = new();
            List<TaskFile> uploadedFiles = new();
            foreach (var item in files)
            {
                if (item.Length == 0)
                {
                    failedFiles.Add($"Failed fileName : {item.FileName} reason:File is empty");
                    continue;
                }

                var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(item.FileName)}";
                var fullDiskPath = Path.Combine(tasksFolderPath, uniqueFileName);
                using var stream = new FileStream(fullDiskPath, FileMode.Create);
                await item.CopyToAsync(stream);
              
                var relativePath = Path.Combine("TasksFolder", uniqueFileName).Replace("\\", "/");
                var taskfile = new TaskFile
                {
                    Name = item.FileName,
                    Path = relativePath, 
                    Size = item.Length
                };

                uploadedFiles.Add(taskfile);
            }
            return new SaveTaskFilesResults { FailedTaskFiles = failedFiles, UploadedtaskFiles = uploadedFiles };
        }

        public async Task<GeneralResponse<string>> ChangeTaskStatus(int taskId, string status)
        {
            var taskItem = await _dbContext.TaskItems.FirstOrDefaultAsync(t => t.Id == taskId);
            if (taskItem == null)
                return GeneralResponse<string>.Fail(new List<string> { $"Task with id {taskId} not found" });

            if (!Enum.TryParse<Task_Status>(status, true, out var taskStatus))
            {
                return GeneralResponse<string>.Fail(new List<string> { $"Invalid status '{status}'"
                                  +" Allowed: Pending, InProgress, InReview, Completed." });
            }

            taskItem.Status = taskStatus;

            _dbContext.TaskItems.Update(taskItem);
            await _dbContext.SaveChangesAsync();
            return GeneralResponse<string>.Success("Task updated successfully.");
        }
        public async Task<GeneralResponse<string>> ChangeTaskPriority(int taskId, string priority)
        {
            var taskItem = await _dbContext.TaskItems.FirstOrDefaultAsync(t => t.Id == taskId);
            if (taskItem == null)
                return GeneralResponse<string>.Fail(new List<string> { $"Task with id {taskId} not found" });

            if (!Enum.TryParse<ProjectPriority>(priority, true, out var taskPriority))
            {
                return GeneralResponse<string>.Fail(new List<string> { $"Invalid priority '{priority}'"
                    + " Allowed: Low, Medium, High, Critical." });
            }
            taskItem.Priority = taskPriority;

            _dbContext.TaskItems.Update(taskItem);
            await _dbContext.SaveChangesAsync();
            return GeneralResponse<string>.Success("Task updated successfully.");
        }
        public async Task<GeneralResponse<List<TaskItemDto?>?>> FilterTaskItemAsync(FilterTaskItemDto dto)
        {
            var tasks = _dbContext.TaskItems.Include(f => f.Files).AsQueryable();

            if (!string.IsNullOrEmpty(dto.Status))
            {
                if (!Enum.TryParse<Task_Status>(dto.Status, true, out var taskStatus))
                    return GeneralResponse<List<TaskItemDto?>?>.Fail(new List<string>
                    {
                        $"Invalid status '{dto.Status}'. Allowed: Pending, InProgress, InReview, Completed."
                    });

                tasks = tasks.Where(s => s.Status == taskStatus);
            }

            if (dto.ProjectId.HasValue)
                tasks = tasks.Where(p => p.ProjectId == dto.ProjectId);

            if (!string.IsNullOrEmpty(dto.AssignedToId))
                tasks = tasks.Where(p => p.AssignedToId == dto.AssignedToId);

            if (dto.TeamId.HasValue)
                tasks = tasks.Where(p => p.TeamId == dto.TeamId);

            var tasksResult = await tasks.ToListAsync();

            var mapped = _mapper.Map<List<TaskItemDto?>>(tasksResult);

            int mappedCount = -1;
            foreach (var task in tasksResult)
            {
                var taskFiles = task.Files.Select(p => p.Path).ToList();
                mappedCount++;

                while (mappedCount < mapped.Count())
                {
                    mapped[mappedCount].FileUrls = taskFiles;
                    break;
                }
            }
            return GeneralResponse<List<TaskItemDto?>?>.Success(mapped);
        }

        public async Task<GeneralResponse<string>> AssignTaskToUser(int taskId, string userId)
        {
            var user = await _dbContext.Users.Select(u => new { UserId = u.Id, IsActive = u.IsActive })
                                 .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user is null) return GeneralResponse<string>.Fail(new List<string> { $"User with id {userId} not found." });
            if (!user.IsActive) return GeneralResponse<string>.Fail(new List<string> { $"User with id {userId} not active." });

            var task = await _dbContext.TaskItems.FirstOrDefaultAsync(t => t.Id == taskId);
            if (task is null) return GeneralResponse<string>.Fail(new List<string> { $"User with id {taskId} not found." });

            task.AssignedToId = userId;

            _dbContext.TaskItems.Update(task);
            await _dbContext.SaveChangesAsync();
            return GeneralResponse<string>.Success("Task has been assigned to the user successfully.");
        }
        public async Task<GeneralResponse<TaskItemDto>?> GetByIdAsync(int taskId)
        {
            var task = await _dbContext.TaskItems.Include(f => f.Files)
                .FirstOrDefaultAsync(t => t.Id == taskId && !t.IsDeleted);
            if (task is null)
                return GeneralResponse<TaskItemDto>.Fail(new List<string> { $"Task with id {taskId} not found" });

            var mappedTaskFiles = _mapper.Map<TaskItemDto>(task);
            mappedTaskFiles.FileUrls = task.Files.Select(p => p.Path).ToList();

            return GeneralResponse<TaskItemDto>.Success(_mapper.Map<TaskItemDto>(mappedTaskFiles));
        }

        public async Task<List<TaskItemDto>> GetAllAsync()
        {
            var tasks = await _dbContext.TaskItems.Where(t => !t.IsDeleted).Include(f => f.Files).ToListAsync();
            var mappedtaskFiles = _mapper.Map<List<TaskItemDto>>(tasks);

            int mappedCount = -1;
            foreach (var task in tasks)
            {
                var taskFiles = task.Files.Select(p => p.Path).ToList();
                mappedCount++;

                while (mappedCount < mappedtaskFiles.Count())
                {
                    mappedtaskFiles[mappedCount].FileUrls = taskFiles;
                    break;
                }
            }
            return mappedtaskFiles;
        }
        public async Task<GeneralResponse<string>> CompleteTaskAsync(int taskId, string UpdatedBy)
        {
            var task = await _dbContext.TaskItems.FirstOrDefaultAsync(t => t.Id == taskId);

            if (task == null)
                return GeneralResponse<string>.Fail(new List<string> { "Task Not Found" });

            if (task.Status == Task_Status.Completed)
                return GeneralResponse<string>.Fail(new List<string> { "Task Already Completed" });

            task.Status = Task_Status.Completed;
            task.UpdatedAt = DateTime.UtcNow;
            task.UpdatedBy = UpdatedBy;

            await _dbContext.SaveChangesAsync();

            return GeneralResponse<string>.Success("Task Completed Successfully");
        }
        public async Task<GeneralResponse<string>> DeleteTaskFileAsync(int taskFileId)
        {
            var taskFile = await _dbContext.TaskFiles.FirstOrDefaultAsync(t => t.Id == taskFileId);

            if (taskFile == null)
                return GeneralResponse<string>.Fail(new List<string> { "File Not Found" });

            if (File.Exists(taskFile.Path))
                File.Delete(taskFile.Path);

            _dbContext.TaskFiles.Remove(taskFile);
            await _dbContext.SaveChangesAsync();

            return GeneralResponse<string>.Success("File Deleted Successfully");
        }
        public async Task<GeneralResponse<string>> DeleteTaskAsync(int taskId, string deletedBy)
        {
            var task = await _dbContext.TaskItems.FirstOrDefaultAsync(t => t.Id == taskId && !t.IsDeleted);
            if (task == null)
                return GeneralResponse<string>.Fail(new List<string> { "Task not found." });
            task.IsDeleted = true;
            task.DeletedAt = DateTime.UtcNow;
            task.DeletedBy = deletedBy;
            await _dbContext.SaveChangesAsync();
            return GeneralResponse<string>.Success("Task deleted successfully.");
        }
    }
}
