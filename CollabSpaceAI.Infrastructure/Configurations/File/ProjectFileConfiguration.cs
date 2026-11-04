namespace CollabSpaceAI.Infrastructure.Persistence.Configurations.File
{
    public class ProjectFileConfiguration : IEntityTypeConfiguration<ProjectFile>
    {
        public void Configure(EntityTypeBuilder<ProjectFile> builder)
        {
            builder.ToTable("ProjectFiles");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(255);

            builder.Property(x => x.Path)
                   .IsRequired()
                   .HasMaxLength(1000);

            builder.Property(x => x.Size)
                   .IsRequired();

            builder.HasOne(x => x.UploadedBy)
                   .WithMany()
                   .HasForeignKey(x => x.UploadedById)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Project)
                   .WithMany(x => x.Files)
                   .HasForeignKey(x => x.ProjectId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.ProjectId);
        }
    }
}
