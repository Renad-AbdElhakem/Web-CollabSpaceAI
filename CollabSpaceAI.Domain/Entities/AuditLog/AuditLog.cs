namespace CollabSpaceAI.Domain.Entities.Logs
{
    public class AuditLog
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Module { get; set; } = null!;
        public string Action { get; set; } = null!;
        public string EntityType { get; set; } = null!;
        public Guid EntityId { get; set; }
        public string IpAddress { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
    }
}