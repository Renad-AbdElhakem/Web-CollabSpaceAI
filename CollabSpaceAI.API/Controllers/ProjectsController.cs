using CollabSpaceAI.Application.DTOs.Files;
using CollabSpaceAI.Application.DTOs.Projects;
using CollabSpaceAI.Application.DTOs.Teams;
using CollabSpaceAI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CollabSpaceAI.API.Controllers
{
    [ApiController]
    [Route("api/projects")]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly IProjectFileService _projectFileService;

        public ProjectsController(IProjectService projectService, IProjectFileService projectFileService)
        {
            _projectService = projectService;
            _projectFileService = projectFileService;
        }

        private string GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        }

        // ==================== PROJECT CRUD ====================

        [HttpPost]
        [ProducesResponseType(typeof(ProjectResponseDto), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateProject([FromBody] CreateProjectDto dto)
        {
            var result = await _projectService.CreateProjectAsync(dto, GetCurrentUserId());
            return CreatedAtAction(nameof(GetProjectById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ProjectResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateProject(int id, [FromBody] UpdateProjectDto dto)
        {
            var result = await _projectService.UpdateProjectAsync(id, dto, GetCurrentUserId());
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> DeleteProject(int id)
        {
            await _projectService.DeleteProjectAsync(id, GetCurrentUserId());
            return NoContent();
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProjectResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProjectById(int id)
        {
            var result = await _projectService.GetProjectByIdAsync(id);
            return Ok(result);
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<ProjectResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllProjects([FromQuery] ProjectFilterDto? filter)
        {
            var result = await _projectService.GetAllProjectsAsync(filter);
            return Ok(result);
        }

        // ==================== PROJECT TEAMS ====================

        [HttpPost("{id}/teams")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> AssignTeamsToProject(int id, [FromBody] AssignTeamsDto dto)
        {
            await _projectService.AssignTeamsToProjectAsync(id, dto.TeamIds, GetCurrentUserId());
            return Ok(new { message = "Teams assigned to project successfully." });
        }

        [HttpDelete("{id}/teams/{teamId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> RemoveTeamFromProject(int id, int teamId)
        {
            await _projectService.RemoveTeamFromProjectAsync(id, teamId, GetCurrentUserId());
            return Ok(new { message = "Team removed from project successfully." });
        }

        [HttpGet("{id}/teams")]
        [ProducesResponseType(typeof(List<TeamResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProjectTeams(int id)
        {
            var result = await _projectService.GetProjectTeamsAsync(id);
            return Ok(result);
        }

        // ==================== PROJECT OVERVIEW ====================

        [HttpGet("{id}/overview")]
        [ProducesResponseType(typeof(ProjectOverviewDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProjectOverview(int id)
        {
            var result = await _projectService.GetProjectOverviewAsync(id);
            return Ok(result);
        }

        // ==================== PROJECT FILES ====================

        [HttpPost("{id}/files")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(List<ProjectFileDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UploadFiles(int id, [FromForm] List<IFormFile> files)
        {
            var result = await _projectFileService.UploadProjectFilesAsync(id, files, GetCurrentUserId());
            return Ok(result);
        }

        [HttpGet("{id}/files")]
        [ProducesResponseType(typeof(List<ProjectFileDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProjectFiles(int id)
        {
            var result = await _projectFileService.GetProjectFilesAsync(id);
            return Ok(result);
        }

        [HttpGet("files/{fileId}/download")]
        public async Task<IActionResult> DownloadFile(int fileId)
        {
            var (stream, contentType, fileName) = await _projectFileService.GetProjectFileForDownloadAsync(fileId);
            return File(stream, contentType, fileName);
        }

        [HttpGet("files/{fileId}/view")]
        public async Task<IActionResult> ViewFile(int fileId)
        {
            var (stream, contentType, fileName) = await _projectFileService.GetProjectFileForDownloadAsync(fileId);
            Response.Headers.Append("Content-Disposition", $"inline; filename=\"{fileName}\"");
            return File(stream, contentType);
        }

        [HttpDelete("files/{fileId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteFile(int fileId)
        {
            await _projectFileService.DeleteProjectFileAsync(fileId, GetCurrentUserId());
            return Ok(new { message = "File deleted successfully." });
        }
    }
}
