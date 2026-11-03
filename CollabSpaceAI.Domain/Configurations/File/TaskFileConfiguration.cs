namespace CollabSpaceAI.Infrastructure.Persistence.Configurations.File
{
    public class TaskFileConfiguration : IEntityTypeConfiguration<TaskFile>
    {
        public void Configure(EntityTypeBuilder<TaskFile> builder)
        {
            builder.ToTable("TaskFiles");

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

            builder.HasCheckConstraint("CK_TaskFiles_Size", "[Size] >= 0");

            builder.HasOne(x => x.Task)
                   .WithMany()
                   .HasForeignKey(x => x.TaskId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.TaskId);
        }
    }
}
     
