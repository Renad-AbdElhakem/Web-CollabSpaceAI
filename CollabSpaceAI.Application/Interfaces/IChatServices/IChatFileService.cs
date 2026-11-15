using CollabSpaceAI.Application.DTOs.Chat;
using CollabSpaceAI.Application.DTOs.TaskDtos;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollabSpaceAI.Application.Interfaces.IChatServices
{
    public interface IChatFileService
    {
        Task<GeneralResponse<SaveChatFilesResults>> SaveFilesAsync(List<IFormFile> files);
    }
}
