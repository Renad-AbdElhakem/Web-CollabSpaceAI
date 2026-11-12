using CollabSpaceAI.Application.DTOs.Files;
using CollabSpaceAI.Application.Interfaces;
using CollabSpaceAI.Domain.Entities.File;
using CollabSpaceAI.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace CollabSpaceAI.Infrastructure.Services
{
    public class ProjectFileService : IProjectFileService
    {
        private readonly CollabSpaceAIDbContext _context;
        private readonly IFileStorageService _fileStorageService;

        public ProjectFileService(CollabSpaceAIDbContext context, IFileStorageService fileStorageService)
        {
            _context = context;
            _fileStorageService = fileStorageService;
        }

        public async Task<List<ProjectFileDto>> UploadProjectFilesAsync(int projectId, List<IFormFile> files, string currentUserId)
        {
            var projectExists = await _context.Projects.AnyAsync(p => p.Id == projectId && !p.IsDeleted);
            if (!projectExists)
            {
                throw new KeyNotFoundException($"Project with ID {projectId} was not found.");
            }

            if (files == null || files.Count == 0)
            {
                throw new ArgumentException("No files were provided for upload.");
            }

            var result = new List<ProjectFileDto>();

            foreach (var file in files)
            {
                if (file.Length == 0) continue;

                var (filePath, fileName, fileSize) = await _fileStorageService.SaveFileAsync(file, $"projects/{projectId}");

                var projectFile = new ProjectFile
                {
                    ProjectId = projectId,
                    UploadedById = currentUserId,
                    Name = fileName,
                    Path = filePath,
                    Size = fileSize
                };

                await _context.ProjectFiles.AddAsync(projectFile);
                await _context.SaveChangesAsync();

                var uploaderName = await _context.Users
                    .Where(u => u.Id == currentUserId)
                    .Select(u => u.UserName)
                    .FirstOrDefaultAsync();

                result.Add(new ProjectFileDto
                {
                    Id = projectFile.Id,
                    Name = projectFile.Name,
                    Path = projectFile.Path,
                    Size = projectFile.Size,
                    ProjectId = projectFile.ProjectId,
                    UploadedById = currentUserId,
                    UploadedByName = uploaderName
                });
            }

            return result;
        }

        public async Task<List<ProjectFileDto>> GetProjectFilesAsync(int projectId)
        {
            var projectExists = await _context.Projects.AnyAsync(p => p.Id == projectId && !p.IsDeleted);
            if (!projectExists)
            {
                throw new KeyNotFoundException($"Project with ID {projectId} was not found.");
            }

            var files = await _context.ProjectFiles
                .Where(pf => pf.ProjectId == projectId)
                .Include(pf => pf.UploadedBy)
                .Select(pf => new ProjectFileDto
                {
                    Id = pf.Id,
                    Name = pf.Name,
                    Path = pf.Path,
                    Size = pf.Size,
                    ProjectId = pf.ProjectId,
                    UploadedById = pf.UploadedById,
                    UploadedByName = pf.UploadedBy != null ? pf.UploadedBy.UserName : null
                })
                .ToListAsync();

            return files;
        }

        public async Task<(FileStream Stream, string ContentType, string FileName)> GetProjectFileForDownloadAsync(int fileId)
        {
            var file = await _context.ProjectFiles.FirstOrDefaultAsync(pf => pf.Id == fileId);
            if (file == null)
            {
                throw new KeyNotFoundException($"File with ID {fileId} was not found.");
            }

            return _fileStorageService.GetFileStream(file.Path);
        }

        public async Task DeleteProjectFileAsync(int fileId, string currentUserId)
        {
            var file = await _context.ProjectFiles.FirstOrDefaultAsync(pf => pf.Id == fileId);
            if (file == null)
            {
                throw new KeyNotFoundException($"File with ID {fileId} was not found.");
            }

            await _fileStorageService.DeleteFileAsync(file.Path);
            _context.ProjectFiles.Remove(file);
            await _context.SaveChangesAsync();
        }
    }
}
