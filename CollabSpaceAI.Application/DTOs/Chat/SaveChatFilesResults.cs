using CollabSpaceAI.Domain.Entities.File;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollabSpaceAI.Application.DTOs.Chat
{
   public class SaveChatFilesResults
    {
        public List<string> FailedChatMessageFiles = new();
        public List<ChatFile> UploadedChatMessageFiles = new();
    }
}
