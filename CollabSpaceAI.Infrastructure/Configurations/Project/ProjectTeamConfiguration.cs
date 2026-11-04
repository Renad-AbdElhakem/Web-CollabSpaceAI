namespace CollabSpaceAI.Infrastructure.Persistence.Configurations.Projects
{
    public class ProjectTeamConfiguration : IEntityTypeConfiguration<ProjectTeam>
    {
        public void Configure(EntityTypeBuilder<ProjectTeam> builder)
        {
            builder.ToTable("ProjectTeams");

            // Composite Primary Key
            builder.HasKey(x => new { x.ProjectId, x.TeamId });

            builder.Property(x => x.ProjectId)
                   .IsRequired();

            builder.Property(x => x.TeamId)
                   .IsRequired();

            builder.HasOne(x => x.Project)
                   .WithMany(x => x.ProjectTeams)
                   .HasForeignKey(x => x.ProjectId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Team)
                   .WithMany(x => x.ProjectTeams)
                   .HasForeignKey(x => x.TeamId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.TeamId);
        }
    }
}
