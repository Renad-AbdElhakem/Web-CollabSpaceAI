using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollabSpaceAI.Application.DTOs.Chat
{
    public class SendChatMessageWithFilesDto : SendChatMessageDto
    {
        public List<IFormFile> ChatUploadedFiles { get; set; } = new();
    }
}
