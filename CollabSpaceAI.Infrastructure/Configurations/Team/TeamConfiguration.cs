namespace CollabSpaceAI.Infrastructure.Persistence.Configurations.Teams
{
    public class TeamConfiguration : IEntityTypeConfiguration<Team>
    {
        public void Configure(EntityTypeBuilder<Team> builder)
        {
            builder.ToTable("Teams");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(x => x.Description)
                   .HasMaxLength(1000);

            builder.HasIndex(x => x.Name)
                   .IsUnique()
                   .HasFilter("[IsDeleted] = 0");
        }
    }
}
