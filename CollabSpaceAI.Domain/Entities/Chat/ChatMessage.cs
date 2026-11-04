namespace CollabSpaceAI.Domain.Entities.Chat
{
    public class ChatMessage 
    {
        public int Id { get; set; }
        public string Content { get; set; } = null!;

        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public string SenderId { get; set; }
        public ApplicationUser Sender { get; set; } = null!;
        public DateTime SendDate { get; set; }= DateTime.Now;
        public ICollection<ChatFile> ChatFiles { get; set; } = new List<ChatFile>();
        public ICollection<MessageReadReceipt> MessageReadReceipts { get; set; } = new List<MessageReadReceipt>();
    }
}
