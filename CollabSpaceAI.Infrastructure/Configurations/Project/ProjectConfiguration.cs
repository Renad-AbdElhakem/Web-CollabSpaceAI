namespace CollabSpaceAI.Infrastructure.Persistence.Configurations.Projects
{
    public class ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.ToTable("Projects", table =>
            {
                table.HasCheckConstraint("CK_Projects_Deadline", "[Deadline] >= [StartDate]");
            });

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

            builder.Property(x => x.Deadline)
                   .IsRequired();

            builder.HasIndex(x => x.Name);
        }
    }
}
