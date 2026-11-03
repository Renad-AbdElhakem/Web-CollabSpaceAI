namespace CollabSpaceAI.Domain.Entities.File
{
    public class ChatFile : FileBase
    {
        public Guid UploadedById { get; set; }
        public ApplicationUser UploadedBy { get; set; } = null!;

        public Guid ChatMessageId { get; set; }
        public ChatMessage ChatMessage { get; set; } = null!;
    }
}
