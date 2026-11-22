using AutoMapper;
using CollabSpaceAI.Application.DTOs.Chat;
using CollabSpaceAI.Application.DTOs.TaskDtos;
using CollabSpaceAI.Application.Interfaces.IChatServices;
using CollabSpaceAI.Domain.Enums;
using CollabSpaceAI.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollabSpaceAI.Infrastructure.Services.ChatService
{
    public class ChatService : IChatService
    {
        private readonly CollabSpaceAIDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly IChatFileService _chatFileService;

        public ChatService(CollabSpaceAIDbContext dbContext, IMapper mapper, IChatFileService chatFileService)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _chatFileService = chatFileService;
        }

        public async Task<GeneralResponse<int?>> SaveMessageAsync(string senderId, SendChatMessageDto dto, List<IFormFile>? files = null,
            SaveChatFilesResults? filesResults = null)
        {
            filesResults ??= new SaveChatFilesResults();
            bool hasFiles = files != null && files.Any();

            if (string.IsNullOrWhiteSpace(dto.Content) && !hasFiles)
                return GeneralResponse<int?>.Fail(new List<string> { "Message must contain text or at least one file" });

            var isSenderInProject = await _dbContext.TeamMembers.AnyAsync(m =>m.UserId == senderId &&
                   _dbContext.ProjectTeams.Any(pt => pt.ProjectId == dto.ProjectId && pt.TeamId == m.TeamId));


            var isUserJoinedProject = await _dbContext.TeamMembers.AnyAsync(m =>
                m.UserId == dto.ReceiverId &&
                _dbContext.ProjectTeams.Any(pt => pt.ProjectId == dto.ProjectId && pt.TeamId == m.TeamId));

            if (!isSenderInProject || !isUserJoinedProject)
                return GeneralResponse<int?>.Fail(new List<string>{ "Sender or receiver does not belong to this project." });


            if (hasFiles)
            {
                var filesResponse = await _chatFileService.SaveFilesAsync(files!);
                if (!filesResponse.IsSuccess)
                    return GeneralResponse<int?>.Fail(filesResponse.ErrorMessages);

                filesResults.FailedChatMessageFiles = filesResponse.Data.FailedChatMessageFiles;
                filesResults.UploadedChatMessageFiles = filesResponse.Data.UploadedChatMessageFiles;
            }

            var isReceiverOnline = await _dbContext.UserConnections.AnyAsync(u => u.UserId == dto.ReceiverId);

            var chatMessage = _mapper.Map<ChatMessage>(dto);
            chatMessage.SenderId = senderId;
            chatMessage.ChatFiles = filesResults.UploadedChatMessageFiles;

            chatMessage.MessageReadReceipts.Add(new MessageReadReceipt
            {
                UserId = dto.ReceiverId,
                MessageStatus = isReceiverOnline ? Message_Status.Delivered : Message_Status.Sent
            });

            await _dbContext.ChatMessages.AddAsync(chatMessage);
            await _dbContext.SaveChangesAsync();

            return GeneralResponse<int?>.Success(chatMessage.Id);
        }
    }
}
