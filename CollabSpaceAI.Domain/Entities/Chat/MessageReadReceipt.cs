namespace CollabSpaceAI.Domain.Entities.Chat
{
    public class MessageReadReceipt
    {
        public int Id { get; set; }
        public DateTime? ReadAt { get; set; }
        public Message_Status MessageStatus { get; set; }
        public int MessageId { get; set; }
        public ChatMessage Message { get; set; } = null!;

        public string UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
    }
}
