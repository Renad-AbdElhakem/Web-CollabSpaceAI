using Microsoft.AspNetCore.Http;

namespace CollabSpaceAI.Application.Interfaces
{
    public interface IFileStorageService
    {
        Task<(string FilePath, string FileName, long FileSize)> SaveFileAsync(IFormFile file, string subFolder);
        Task<bool> DeleteFileAsync(string relativePath);
        (FileStream Stream, string ContentType, string FileName) GetFileStream(string relativePath);
    }
}
