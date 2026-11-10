using AutoMapper;
using CollabSpaceAI.Application.DTOs.Chat;
using CollabSpaceAI.Domain.Entities.Chat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollabSpaceAI.Application.AutoMappers.ChatMessageAutoMapper
{
    public class ChatMessageProfile : Profile
    {
        public ChatMessageProfile()
        {
            CreateMap<SendChatMessageDto, ChatMessage>();
        }
    }
}
