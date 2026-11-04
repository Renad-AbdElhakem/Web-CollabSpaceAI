namespace CollabSpaceAI.Infrastructure.Persistence.Configurations.File
{
    public class TaskFileConfiguration : IEntityTypeConfiguration<TaskFile>
    {
        public void Configure(EntityTypeBuilder<TaskFile> builder)
        {
            builder.ToTable("TaskFiles");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(255);

            builder.Property(x => x.Path)
                   .IsRequired()
                   .HasMaxLength(1000);

            builder.Property(x => x.Size)
                   .IsRequired();

            builder.HasOne(x => x.Task)
                   .WithMany(x => x.Files)
                   .HasForeignKey(x => x.TaskId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.TaskId);
        }
    }
}
