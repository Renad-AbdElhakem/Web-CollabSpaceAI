using CollabSpaceAI.Domain.Entities.App;
using CollabSpaceAI.Domain.Entities.Projects;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollabSpaceAI.Application.DTOs.Chat
{
    public class SendChatMessageDto
    {
        public int ProjectId { get; set; }
        public string ReceiverId { get; set; }
        public string? Content { get; set; } 
        public List<IFormFile> ChatUploadedFiles { get; set; } = new List<IFormFile>(); 
    }
}
