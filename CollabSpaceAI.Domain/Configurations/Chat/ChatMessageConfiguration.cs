namespace CollabSpaceAI.Infrastructure.Persistence.Configurations.Chat
{
    public class ChatMessageConfiguration : IEntityTypeConfiguration<ChatMessage>
    {
        public void Configure(EntityTypeBuilder<ChatMessage> builder)
        {
            builder.ToTable("ChatMessages");

            builder.Property(x => x.Content)
                   .IsRequired()
                   .HasMaxLength(5000);

            builder.HasOne(x => x.Project)
                   .WithMany()
                   .HasForeignKey(x => x.ProjectId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Sender)
                   .WithMany(x => x.ChatMessages)
                   .HasForeignKey(x => x.SenderId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ReplyTo)
                   .WithMany(x => x.Replies)
                   .HasForeignKey(x => x.ReplyToId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.ProjectId, x.CreatedAt });

            builder.HasIndex(x => x.SenderId);
        }
    }
}