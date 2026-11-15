using CollabSpaceAI.API.Hubs.ChatHub;
using CollabSpaceAI.Application.DTOs.Chat;
using CollabSpaceAI.Application.Interfaces.IChatServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace CollabSpaceAI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {

        private readonly IChatService _chatService;
        private readonly IHubContext<ChatMessageHub> _hubContext;

        public ChatController(IChatService chatService, IHubContext<ChatMessageHub> hubContext)
        {
            _chatService = chatService;
            _hubContext = hubContext;
        }

        [HttpPost("send-with-files")]
        public async Task<IActionResult> SendWithFiles([FromForm] SendChatMessageWithFilesDto dto)
        {
            var senderId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            if (dto.ChatUploadedFiles == null || !dto.ChatUploadedFiles.Any())
                return BadRequest("At least one file is required");

            SaveChatFilesResults filesResults = new();

            var result = await _chatService.SaveMessageAsync(senderId, dto, dto.ChatUploadedFiles, filesResults);

            if (!result.IsSuccess)
                return BadRequest(result);

            await _hubContext.Clients.User(dto.ReceiverId).SendAsync("NewMessage", new
            {
                SenderId = senderId,
                MessageId = result.Data,
                Message = dto.Content,
                Files = filesResults.UploadedChatMessageFiles.Select(f => new { f.Name, f.Path, f.Size })
            });

            return Ok(new
            {
                MessageId = result.Data,
                FailedFiles = filesResults.FailedChatMessageFiles
            });
        }
    }
}
