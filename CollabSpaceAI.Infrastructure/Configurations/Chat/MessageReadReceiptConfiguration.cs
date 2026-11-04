namespace CollabSpaceAI.Infrastructure.Persistence.Configurations.Chat
{
    public class MessageReadReceiptConfiguration : IEntityTypeConfiguration<MessageReadReceipt>
    {
        public void Configure(EntityTypeBuilder<MessageReadReceipt> builder)
        {
            builder.ToTable("MessageReadReceipts");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ReadAt)
                   .IsRequired();

            builder.HasOne(x => x.Message)
                   .WithMany(x => x.MessageReadReceipts)
                   .HasForeignKey(x => x.MessageId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.User)
                   .WithMany()
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.MessageId, x.UserId })
                   .IsUnique();
        }
    }
}
