using CollabSpaceAI.Application.DTOs.Files;
using Microsoft.AspNetCore.Http;

namespace CollabSpaceAI.Application.Interfaces
{
    public interface IProjectFileService
    {
        Task<List<ProjectFileDto>> UploadProjectFilesAsync(int projectId, List<IFormFile> files, string currentUserId);
        Task<List<ProjectFileDto>> GetProjectFilesAsync(int projectId);
        Task<(FileStream Stream, string ContentType, string FileName)> GetProjectFileForDownloadAsync(int fileId);
        Task DeleteProjectFileAsync(int fileId, string currentUserId);
    }
}
