using AutoMapper;
using CollabSpaceAI.Application.DTOs.Chat;
using CollabSpaceAI.Application.DTOs.TaskDtos;
using CollabSpaceAI.Domain.Entities.Chat;
using CollabSpaceAI.Domain.Entities.File;
using CollabSpaceAI.Domain.Enums;
using CollabSpaceAI.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace CollabSpaceAI.API.Hubs.ChatHub
{
    [Authorize]
    public class ChatMessageHub : Hub
    {
        private readonly CollabSpaceAIDbContext _dbContext;
        private readonly IMapper _mapper;

        public ChatMessageHub(CollabSpaceAIDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        [HubMethodName("sendmessage")]
        public async Task SendMessage(SendChatMessageDto sendChatDto)
        {
            var senderId = Context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(sendChatDto.Content) &&
                (sendChatDto.ChatUploadedFiles == null || !sendChatDto.ChatUploadedFiles.Any()))
            {
                await Clients.Caller.SendAsync("ValidationError", new
                {
                    Message = "Message must contain text or at least one file"
                });
                return;
            }

            var UserJoinedTeams = await _dbContext.TeamMembers
                .Where(m => m.UserId == sendChatDto.ReceiverId)
                .ToListAsync();

            bool isUserJoinedProject = false;

            foreach (var UserJoinedTeam in UserJoinedTeams)
            {
                if (_dbContext.ProjectTeams.Any(pt => pt.ProjectId == sendChatDto.ProjectId && pt.TeamId == UserJoinedTeam.TeamId))
                {
                    isUserJoinedProject = true;
                    break;
                }
            }

            if (!isUserJoinedProject)
            {
                await Clients.Caller.SendAsync("ValidationError", new
                {
                    ReceiverId = sendChatDto.ReceiverId,
                    Message = $"User doesn't belong to project {sendChatDto.ProjectId}"
                });
                return;
            }

            SaveChatFilesResults filesChatMessageReults = new();

            if (sendChatDto.ChatUploadedFiles != null && sendChatDto.ChatUploadedFiles.Any())
            {
                filesChatMessageReults = await UploadedTaskFiles(sendChatDto.ChatUploadedFiles);

                if (filesChatMessageReults.FailedChatMessageFiles.Count() == sendChatDto.ChatUploadedFiles.Count())
                {
                    await Clients.Caller.SendAsync("ValidationError", new
                    {
                        ReceiverId = sendChatDto.ReceiverId,
                        Message = "All uploaded files are empty"
                    });
                    return;
                }
            }

            var isReceiverOnline = await _dbContext.UserConnections.AnyAsync(u => u.UserId == sendChatDto.ReceiverId);

            var chatMessage = _mapper.Map<ChatMessage>(sendChatDto);
            chatMessage.SenderId = senderId;
            chatMessage.ChatFiles = filesChatMessageReults.UploadedChatMessageFiles;

            chatMessage.MessageReadReceipts.Add(new MessageReadReceipt
            {
                UserId = sendChatDto.ReceiverId,
                MessageStatus = isReceiverOnline ? Message_Status.Delivered : Message_Status.Sent
            });

            await _dbContext.ChatMessages.AddAsync(chatMessage);
            await _dbContext.SaveChangesAsync();

            if (filesChatMessageReults.FailedChatMessageFiles.Any())
                await Clients.Caller.SendAsync("FilesUploadFailed", new
                {
                    MessageId = chatMessage.Id,
                    FailedFiles = filesChatMessageReults.FailedChatMessageFiles
                });

            await Clients.User(sendChatDto.ReceiverId).SendAsync("NewMessage", new
            {
                SenderId = senderId,
                MessageId = chatMessage.Id,
                Message = sendChatDto.Content,
            });
        }

        //[HubMethodName("Readmessage")]
        //public async Task ReadMessage(int messageId)
        //{
        //    var userId = Context.User.FindFirstValue(ClaimTypes.NameIdentifier);

        //    var message = await _dbContext.MessageReadReceipts.Include(cm => cm.Message)
        //                 .FirstOrDefaultAsync(m => m.MessageId == messageId && m.UserId == userId);

        //    if (message == null) return;

        //    message.ReadAt = DateTime.UtcNow;
        //    message.MessageStatus = Message_Status.Read;

        //    _dbContext.Update(message);
        //    await _dbContext.SaveChangesAsync();

        //    await Clients.User(message.Message.SenderId).SendAsync("MessageRead", new
        //    {
        //        MessageId = messageId,
        //        ReaderId = userId,
        //        ReadAt = message.ReadAt
        //    });
        //}
        [HubMethodName("onlineusers")]
        public async Task OnlineUsers()
        {
            var onlineUsers = await _dbContext.UserConnections
                                 .Select(c => new UserConnectionDto
                                 {
                                     UserId = c.UserId,
                                     UserName = c.User.UserName
                                 })
                                 .Distinct()
                                 .ToListAsync();

            await Clients.Caller.SendAsync("OnlineUsers", onlineUsers);

        }

        [HubMethodName("readchat")]
        public async Task ReadChat(string userId, int projectId, int page = 1, int pageSize = 20)
        {
            var currentUserId = Context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 50) pageSize = 20;

            var messages = await _dbContext.ChatMessages
                .Where(m => m.ProjectId == projectId &&
                    m.MessageReadReceipts.Any(rec =>
                        (rec.UserId == userId && m.SenderId == currentUserId) ||
                        (rec.UserId == currentUserId && m.SenderId == userId)))
                .OrderByDescending(m => m.SendDate)
                .ThenByDescending(m => m.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new ChatMessageDto
                {
                    Id = m.Id,
                    Content = m.Content,
                    SenderId = m.SenderId,
                    SendDate = m.SendDate,
                    Status = m.MessageReadReceipts.Select(r => r.MessageStatus).FirstOrDefault(),
                    ReadAt = m.MessageReadReceipts.Select(r => r.ReadAt).FirstOrDefault(),
                    Files = m.ChatFiles.Select(f => new ChatFileDto
                    {
                        Id = f.Id,
                        Name = f.Name,
                        Path = f.Path,
                        Size = f.Size,
                        UploadAt = f.UploadAt
                    }).ToList()
                })
                .ToListAsync();

            await Clients.Caller.SendAsync("UserChat", messages);
        }

        [HubMethodName("getchats")]
        public async Task GetChats(int projectId)
        {
            var currentUserId = Context.User.FindFirstValue(ClaimTypes.NameIdentifier);

           
            var myMessages = await _dbContext.ChatMessages
                .Where(m => m.ProjectId == projectId &&
                    (m.SenderId == currentUserId ||
                     m.MessageReadReceipts.Any(r => r.UserId == currentUserId)))
                .OrderByDescending(m => m.SendDate)
                .ThenByDescending(m => m.Id)
                .Select(m => new
                {
                    m.Content,
                    m.SendDate,
                    OtherUserId = m.SenderId == currentUserId
                        ? m.MessageReadReceipts.Select(r => r.UserId).First()
                        : m.SenderId
                })
                .ToListAsync();

          
            var lastPerUser = myMessages
                .GroupBy(m => m.OtherUserId)
                .Select(g => g.First())
                .ToList();

            var ids = lastPerUser.Select(m => m.OtherUserId).ToList();
            var names = await _dbContext.Users
                .Where(u => ids.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.UserName);

           
            var unread = await _dbContext.MessageReadReceipts
                .Where(r => r.UserId == currentUserId &&
                            r.MessageStatus != Message_Status.Read &&
                            r.Message.ProjectId == projectId)
                .GroupBy(r => r.Message.SenderId)
                .Select(g => new { SenderId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.SenderId, x => x.Count);

            var chats = lastPerUser.Select(m => new ChatListItemDto
            {
                UserId = m.OtherUserId,
                UserName = names.GetValueOrDefault(m.OtherUserId),
                LastMessage = m.Content,
                LastMessageDate = m.SendDate,
                UnreadCount = unread.GetValueOrDefault(m.OtherUserId)
            }).ToList();

            await Clients.Caller.SendAsync("UserChats", chats);
        }


        public override async Task OnConnectedAsync()
        {
            await _dbContext.UserConnections.AddAsync(new UserConnection
            {
                ConnectionId = Context.ConnectionId,
                UserId = Context.User.FindFirstValue(ClaimTypes.NameIdentifier)
            });
            await _dbContext.SaveChangesAsync();

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await _dbContext.UserConnections
                .Where(c => c.ConnectionId == Context.ConnectionId)
                .ExecuteDeleteAsync();

            await base.OnDisconnectedAsync(exception);
        }



        private async Task<SaveChatFilesResults> UploadedTaskFiles(List<IFormFile> files)
        {
            var tasksFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "ChatMessageFilesFolder");
            Directory.CreateDirectory(tasksFolderPath);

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
                var filePath = Path.Combine(tasksFolderPath, uniqueFileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await item.CopyToAsync(stream);

                var taskfile = new ChatFile
                {
                    Name = item.FileName,
                    Path = filePath,
                    Size = item.Length,

                };

                uploadedFiles.Add(taskfile);
            }
            return new SaveChatFilesResults { FailedChatMessageFiles = failedFiles, UploadedChatMessageFiles = uploadedFiles };
        }



    }
}
