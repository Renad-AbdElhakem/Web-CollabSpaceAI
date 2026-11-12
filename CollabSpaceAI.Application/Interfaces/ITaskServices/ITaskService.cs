using CollabSpaceAI.Application.DTOs.TaskDtos;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollabSpaceAI.Application.Interfaces.TaskService
{
    public interface ITaskService
    {
        Task<GeneralResponse<int?>> CreateTaskAsync(int projectId, CreateTaskItemDto dto);
        Task<GeneralResponse<int?>> AddNewFileTaskAsync(int taskItemId, List<IFormFile> files);
        Task<GeneralResponse<string>> ChangeTaskStatus(int taskId, string status);
        Task<GeneralResponse<string>> ChangeTaskPriority(int taskId, string priority);
        Task<GeneralResponse<List<TaskItemDto?>?>> FilterTaskItemAsync(FilterTaskItemDto dto);
        Task<GeneralResponse<string>> AssignTaskToUser(int taskId, string userId);
        Task<GeneralResponse<TaskItemDto>?> GetByIdAsync(int taskId);
        Task<List<TaskItemDto>> GetAllAsync();
        Task<GeneralResponse<string>> CompleteTaskAsync(int taskId, string deletedBy);
        Task<GeneralResponse<string>> DeleteTaskAsync(int taskId, string deletedBy);
        Task<GeneralResponse<string>> DeleteTaskFileAsync(int taskFileId);
    }
}
