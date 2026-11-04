namespace CollabSpaceAI.Domain.Entities.Logs
{
    public class AuditLog
    {
        public int Id { get; set; } 

        public string Module { get; set; } = null!;
        public string Action { get; set; } = null!;
        public string EntityType { get; set; } = null!;
        public string EntityId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
    }
}