using CollabSpaceAI.Application.DTOs.Chat;
using CollabSpaceAI.Application.DTOs.TaskDtos;
using CollabSpaceAI.Domain.Entities.File;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollabSpaceAI.Application.Interfaces.IChatServices
{
    public interface IChatService
    {
        Task<GeneralResponse<int?>> SaveMessageAsync(string senderId,SendChatMessageDto dto,List<IFormFile>? files = null,
            SaveChatFilesResults? filesResults = null);
    }
}
