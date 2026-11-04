namespace CollabSpaceAI.Infrastructure.Persistence.Configurations.Logs
{
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.ToTable("AuditLogs");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.Module)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(x => x.Action)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(x => x.EntityType)
                   .IsRequired()
                   .HasMaxLength(100);

          
            builder.Property(x => x.CreatedAt)
                   .IsRequired();


            builder.HasIndex(x => new { x.EntityType, x.EntityId });

            builder.HasIndex(x => new { x.UserId, x.CreatedAt });
        }
    }
}