using CollabSpaceAI.Application.DTOs.TaskDtos;
using CollabSpaceAI.Application.Interfaces.TaskService;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Security.Claims;

namespace CollabSpaceAI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;
        private readonly IValidator<CreateTaskItemDto> _validator;

        public TaskController(ITaskService taskService, IValidator<CreateTaskItemDto> validator)
        {
            _taskService = taskService;
            _validator = validator;
        }


        [HttpPost("{projectId}")]
        public async Task<IActionResult> CreateTaskAsync(int projectId, [FromForm] CreateTaskItemDto dto)
        {
            var validatorResult = await _validator.ValidateAsync(dto);
            if (!validatorResult.IsValid)
            {
                return BadRequest(new
                {
                    error = validatorResult.Errors.Select(e => new
                    {
                        PropertyField = e.PropertyName,
                        Message = e.ErrorMessage
                    })
                });
            }
            var result = await _taskService.CreateTaskAsync(projectId, dto);
            return result.IsSuccess ? Ok(result) : NotFound(result.ErrorMessages);
        }

        [HttpPost("task-files/{taskItemId}")]
        public async Task<IActionResult> AddNewFileTask(int taskItemId, [FromForm] List<IFormFile> files)
        {
            var result = await _taskService.AddNewFileTaskAsync(taskItemId, files);

            return result.IsSuccess ? Ok(result) : NotFound(result.ErrorMessages);
        }

        [HttpPatch("{taskId}/status")]
        public async Task<IActionResult> ChangeTaskStatus(int taskId, [FromQuery] string status)
        {
            var result = await _taskService.ChangeTaskStatus(taskId, status);
            return result.IsSuccess ? Ok(result) : NotFound(result.ErrorMessages);
        }

        [HttpPatch("{taskId}/priority")]
        public async Task<IActionResult> ChangeTaskPriority(int taskId, [FromQuery] string priority)
        {
            var result = await _taskService.ChangeTaskPriority(taskId, priority);
            return result.IsSuccess ? Ok(result) : NotFound(result.ErrorMessages);
        }

        [HttpGet("filter")]
        public async Task<IActionResult> FilterTaskItemAsync([FromQuery] FilterTaskItemDto dto)
        {
            var result = await _taskService.FilterTaskItemAsync(dto);
            return Ok(result);
        }

        [HttpPatch("{taskId}/assign/{userId}")]
        public async Task<IActionResult> AssignTaskToUser(int taskId, string userId)
        {
            var result = await _taskService.AssignTaskToUser(taskId, userId);
            return result.IsSuccess ? Ok(result) : NotFound(result.ErrorMessages);
        }

        [HttpGet("my-tasks")]
        public async Task<IActionResult> GetMyTasks()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var filterDto = new FilterTaskItemDto { AssignedToId = currentUserId };
            var result = await _taskService.FilterTaskItemAsync(filterDto);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var result = await _taskService.GetByIdAsync(id);
            return result.IsSuccess ? Ok(result) : NotFound(result.ErrorMessages);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await _taskService.GetAllAsync();
            return Ok(result);
        }

        [HttpPatch("Complete/{taskId}")]
        public async Task<IActionResult> CompleteTask(int taskId, [FromQuery] string? updatedBy = null)
        {
            var user = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? updatedBy ?? "System";
            var result = await _taskService.CompleteTaskAsync(taskId, user);
            return result.IsSuccess ? Ok(result) : NotFound(result.ErrorMessages);
        }

        [HttpDelete("{taskId}")]
        public async Task<IActionResult> DeleteTask(int taskId, [FromQuery] string? deletedBy = null)
        {
            var user = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? deletedBy ?? "System";
            var result = await _taskService.DeleteTaskAsync(taskId, user);
            return result.IsSuccess ? Ok(result) : NotFound(result.ErrorMessages);
        }

        [HttpDelete("delete-file/{taskFileId}")]
        public async Task<IActionResult> DeleteTaskFile(int taskFileId)
        {
            var result = await _taskService.DeleteTaskFileAsync(taskFileId);
            return result.IsSuccess ? Ok(result) : NotFound(result.ErrorMessages);
        }
    }
}
