namespace CollabSpaceAI.Infrastructure.Persistence.Configurations.Chat
{
    public class MessageReadReceiptConfiguration : IEntityTypeConfiguration<MessageReadReceipt>
    {
        public void Configure(EntityTypeBuilder<MessageReadReceipt> builder)
        {
            builder.ToTable("MessageReadReceipts");

            builder.HasOne(x => x.Message)
                   .WithMany(x => x.MessageReadReceipts)
                   .HasForeignKey(x => x.MessageId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.User)
                   .WithMany(x => x.MessageReadReceipts)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.MessageId, x.UserId })
                   .IsUnique();
        }
    }
}