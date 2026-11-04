namespace CollabSpaceAI.Infrastructure.Persistence.Configurations.Projects
{
    public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
    {
        public void Configure(EntityTypeBuilder<TaskItem> builder)
        {
            builder.ToTable("TaskItems");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(x => x.Description)
                   .HasMaxLength(2000);

            builder.Property(x => x.Status)
                   .IsRequired()
                   .HasConversion<int>();

            builder.Property(x => x.Priority)
                   .IsRequired()
                   .HasConversion<int>();

            builder.Property(x => x.StartDate)
                   .IsRequired();

            builder.Property(x => x.EndDate)
                   .IsRequired();

            builder.Property(x => x.ProjectId)
                   .IsRequired();

            builder.Property(x => x.AssignedToId)
                   .IsRequired();

            builder.Property(x => x.TeamId)
                   .IsRequired();

            builder.HasOne(x => x.Project)
                   .WithMany(x => x.TaskItems)
                   .HasForeignKey(x => x.ProjectId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.AssignedTo)
                   .WithMany(x => x.TaskItems)
                   .HasForeignKey(x => x.AssignedToId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Team)
                   .WithMany(x => x.TaskItems)
                   .HasForeignKey(x => x.TeamId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.ProjectId, x.TeamId });
            builder.HasIndex(x => x.AssignedToId);
            builder.HasIndex(x => x.Status);
        }
    }
}
