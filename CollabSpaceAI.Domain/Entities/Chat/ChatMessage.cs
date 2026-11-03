namespace CollabSpaceAI.Domain.Entities.Chat
{
    public class ChatMessage : BaseEntity
    {
        public string Content { get; set; } = null!;

        public Guid ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public Guid SenderId { get; set; }
        public ApplicationUser Sender { get; set; } = null!;

        public Guid? ReplyToId { get; set; }
        public ChatMessage? ReplyTo { get; set; }

        public ICollection<ChatMessage> Replies { get; set; } = new List<ChatMessage>();
        public ICollection<ChatFile> ChatFiles { get; set; } = new List<ChatFile>();
        public ICollection<MessageReadReceipt> MessageReadReceipts { get; set; } = new List<MessageReadReceipt>();
    }
}
