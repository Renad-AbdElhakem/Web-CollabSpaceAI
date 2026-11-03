namespace CollabSpaceAI.Domain.Entities.Logs
{
    public class AuditLog : BaseEntity
    {
        public string Module { get; set; } = null!;
        public string Action { get; set; } = null!;
        public string EntityType { get; set; } = null!;
        public Guid EntityId { get; set; }
        public string IpAddress { get; set; } = null!;

        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
    }
}
