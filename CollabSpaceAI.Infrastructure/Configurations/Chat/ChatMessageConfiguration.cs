namespace CollabSpaceAI.Infrastructure.Persistence.Configurations.Chat
{
    public class ChatMessageConfiguration : IEntityTypeConfiguration<ChatMessage>
    {
        public void Configure(EntityTypeBuilder<ChatMessage> builder)
        {
            builder.ToTable("ChatMessages");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Content)
                   .IsRequired()
                   .HasMaxLength(5000);

            builder.Property(x => x.SendDate)
                   .IsRequired();

            builder.HasOne(x => x.Project)
                   .WithMany(x => x.ChatMessages)
                   .HasForeignKey(x => x.ProjectId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Sender)
                   .WithMany(x => x.ChatMessages)
                   .HasForeignKey(x => x.SenderId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.ProjectId);
            builder.HasIndex(x => x.SenderId);
        }
    }
}
