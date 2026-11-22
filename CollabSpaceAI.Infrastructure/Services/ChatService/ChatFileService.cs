using CollabSpaceAI.Application.DTOs.Chat;
using CollabSpaceAI.Application.DTOs.TaskDtos;
using CollabSpaceAI.Application.Interfaces.IChatServices;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollabSpaceAI.Infrastructure.Services.ChatService
{
    public class ChatFileService : IChatFileService
    {
        public async Task<GeneralResponse<SaveChatFilesResults>> SaveFilesAsync(List<IFormFile> files)
        {
            var results = await UploadedChatFiles(files);

            if (results.FailedChatMessageFiles.Count() == files.Count())
                return GeneralResponse<SaveChatFilesResults>.Fail(new List<string> { "All files uploaded are empty" });

            return GeneralResponse<SaveChatFilesResults>.Success(results);
        }

        private async Task<SaveChatFilesResults> UploadedChatFiles(List<IFormFile> files)
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "ChatMessageFilesFolder");
            Directory.CreateDirectory(folderPath);

            List<string> failedFiles = new();
            List<ChatFile> uploadedFiles = new();

            foreach (var item in files)
            {
                if (item.Length == 0)
                {
                    failedFiles.Add($"Failed fileName : {item.FileName} reason:File is empty");
                    continue;
                }

                var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(item.FileName)}";
                var fullDiskPath = Path.Combine(folderPath, uniqueFileName);
                using var stream = new FileStream(fullDiskPath, FileMode.Create);
                await item.CopyToAsync(stream);

                var relativePath = Path.Combine("ChatMessageFilesFolder", uniqueFileName).Replace("\\", "/");
                uploadedFiles.Add(new ChatFile
                {
                    Name = item.FileName,
                    Path = relativePath,
                    Size = item.Length
                });
            }

            return new SaveChatFilesResults
            {
                FailedChatMessageFiles = failedFiles,
                UploadedChatMessageFiles = uploadedFiles
            };
        }
    }

}
