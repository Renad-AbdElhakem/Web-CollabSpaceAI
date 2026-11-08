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

            if (!dto.TaskFiles.Any())
                return GeneralResponse<int?>.Fail(new List<string> { $"No files uploaded" });

            var taskFilesResults = await UploadedTaskFiles(dto.TaskFiles);

            if (taskFilesResults.FailedTaskFiles.Count() == dto.TaskFiles.Count())
                return GeneralResponse<int?>.Fail(new List<string> { $" All files uploaded are empty" });

            var taskItem = _mapper.Map<TaskItem>(dto);
            taskItem.ProjectId = projectId;
            taskItem.Status = Task_Status.Pending;
            taskItem.Files = taskFilesResults.UploadedtaskFiles;

            await _dbContext.TaskItems.AddAsync(taskItem);
            await _dbContext.SaveChangesAsync();

            if (taskFilesResults.FailedTaskFiles.Any())
                return GeneralResponse<int?>.Success(taskItem.Id, taskFilesResults.FailedTaskFiles);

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

                var filePath = Path.Combine(tasksFolderPath, item.FileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await item.CopyToAsync(stream);

                var taskfile = new TaskFile
                {
                    Name = item.FileName,
                    Path = filePath,
                    Size = item.Length,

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

            var taskStatus = Enum.Parse<Task_Status>(status, true);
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

            var taskPriority = Enum.Parse<ProjectPriority>(priority, true);
            taskItem.Priority = taskPriority;

            _dbContext.TaskItems.Update(taskItem);
            await _dbContext.SaveChangesAsync();
            return GeneralResponse<string>.Success("Task updated successfully.");
        }
        public async Task<List<TaskItemDto?>?> FilterTaskItemAsync(FilterTaskItemDto dto)
        {
            var tasks = _dbContext.TaskItems.AsQueryable();

            if (!string.IsNullOrEmpty(dto.Status))
            {
                var taskStatus = Enum.Parse<Task_Status>(dto.Status, true);
                tasks = tasks.Where(s => s.Status == taskStatus);
            }

            if (dto.ProjectId.HasValue)
                tasks = tasks.Where(p => p.ProjectId == dto.ProjectId);

            if (!string.IsNullOrEmpty(dto.AssignedToId))
                tasks = tasks.Where(p => p.AssignedToId == dto.AssignedToId);

            if (dto.TeamId.HasValue)
                tasks = tasks.Where(p => p.TeamId == dto.TeamId);

            var tasksResult = await tasks.ToListAsync();

            return _mapper.Map<List<TaskItemDto?>>(tasksResult);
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
            var task = await _dbContext.TaskItems.FirstOrDefaultAsync(t => t.Id == taskId);
            if (task is null)
                return GeneralResponse<TaskItemDto>.Fail(new List<string> { $"Task with id {taskId} not found" });
     
            return GeneralResponse<TaskItemDto>.Success(_mapper.Map<TaskItemDto>(task));
        }

        public async Task<List<TaskItemDto>> GetAllAsync()
        {
            var tasks = await _dbContext.TaskItems.ToListAsync();
            return _mapper.Map<List<TaskItemDto>>(tasks);
        }
        public async Task<GeneralResponse<string>> CompleteTaskAsync(int taskId, string deletedBy)
        {
            var task = await _dbContext.TaskItems.FirstOrDefaultAsync(t => t.Id == taskId);

            if (task == null)
                return GeneralResponse<string>.Fail(new List<string> { "Task Not Found" });

            if (task.Status == Task_Status.Completed)
                return GeneralResponse<string>.Fail(new List<string> { "Task Already Completed" });

            task.Status = Task_Status.Completed;
            task.IsDeleted = true;
            task.DeletedBy = deletedBy;
           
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
    }
}
