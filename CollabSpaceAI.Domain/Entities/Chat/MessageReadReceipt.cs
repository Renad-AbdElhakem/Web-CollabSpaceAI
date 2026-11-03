namespace CollabSpaceAI.Domain.Entities.Chat
{
    public class MessageReadReceipt : BaseEntity
    {
        public Guid MessageId { get; set; }
        public ChatMessage Message { get; set; } = null!;

        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
    }
}
