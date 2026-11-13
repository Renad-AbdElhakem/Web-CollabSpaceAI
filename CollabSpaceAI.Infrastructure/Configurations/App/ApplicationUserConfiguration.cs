namespace CollabSpaceAI.Infrastructure.Persistence.Configurations.App
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.ToTable("AspNetUsers", table =>
            {
                table.HasCheckConstraint("CK_AspNetUsers_YearsOfExperience", "[YearsOfExperience] >= 0");
            });

            builder.Property(x => x.FullName)
                   .HasMaxLength(150)
                   .IsRequired();

            builder.Property(x => x.JobTitle)
                   .HasMaxLength(100);

            builder.Property(x => x.YearsOfExperience)
                   .IsRequired();

            builder.Property(x => x.ProfilePictureUrl)
                   .HasMaxLength(500);

            builder.Property(x => x.RefreshToken)
                   .HasMaxLength(500);
        }
    }
}
