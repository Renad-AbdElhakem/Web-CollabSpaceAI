using CollabSpaceAI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollabSpaceAI.Application.DTOs.Chat
{
   public class ChatMessageDto
    {
        public int Id { get; set; }
        public string? Content { get; set; }
        public string SenderId { get; set; } = null!;
        public DateTime SendDate { get; set; }
        public Message_Status ?Status { get; set; }
        public DateTime? ReadAt { get; set; }
        public List<ChatFileDto> Files { get; set; } = new();
    }
}
