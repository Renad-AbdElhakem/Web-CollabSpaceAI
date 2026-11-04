namespace CollabSpaceAI.Domain.Entities.File
{
    public class ChatFile : FileBase
    {
 
        public DateTime UploadAt { get; set; }= DateTime.UtcNow;
        public int ChatMessageId { get; set; }
        public ChatMessage ChatMessage { get; set; } = null!;
    }
}
