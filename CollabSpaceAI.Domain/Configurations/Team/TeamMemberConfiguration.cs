namespace CollabSpaceAI.Infrastructure.Persistence.Configurations.Teams
{
    public class TeamMemberConfiguration : IEntityTypeConfiguration<TeamMember>
    {
        public void Configure(EntityTypeBuilder<TeamMember> builder)
        {
            builder.ToTable("TeamMembers");

            builder.Property(x => x.UserId)
                   .IsRequired();

            builder.Property(x => x.TeamId)
                   .IsRequired();

            builder.Property(x => x.IsActive)
                   .IsRequired();

            builder.Property(x => x.JoinedAt)
                   .IsRequired();

            builder.HasOne(x => x.User)
                   .WithMany(x => x.TeamMembers)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Team)
                   .WithMany(x => x.TeamMembers)
                   .HasForeignKey(x => x.TeamId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.UserId, x.TeamId })
                   .IsUnique()
                   .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(x => x.TeamId);
        }
    }
}