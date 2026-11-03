namespace CollabSpaceAI.Infrastructure.Persistence.Configurations.File
{
    public class ChatFileConfiguration : IEntityTypeConfiguration<ChatFile>
    {
        public void Configure(EntityTypeBuilder<ChatFile> builder)
        {
            builder.ToTable("ChatFiles");

            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(255);

            builder.Property(x => x.Path)
                   .IsRequired()
                   .HasMaxLength(1000);

            builder.Property(x => x.Size)
                   .IsRequired();

            builder.Property(x => x.MimeType)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.HasCheckConstraint("CK_ChatFiles_Size", "[Size] >= 0");

            builder.HasOne(x => x.UploadedBy)
                   .WithMany()
                   .HasForeignKey(x => x.UploadedById)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ChatMessage)
                   .WithMany(x => x.ChatFiles)
                   .HasForeignKey(x => x.ChatMessageId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}