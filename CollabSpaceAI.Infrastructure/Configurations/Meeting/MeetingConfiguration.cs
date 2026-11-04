namespace CollabSpaceAI.Infrastructure.Persistence.Configurations.Meetings
{
    public class MeetingConfiguration : IEntityTypeConfiguration<Meeting>
    {
        public void Configure(EntityTypeBuilder<Meeting> builder)
        {
            builder.ToTable("Meetings", table =>
            {
                table.HasCheckConstraint("CK_Meetings_EndTime", "[EndTime] > [StartTime]");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(x => x.Description)
                   .HasMaxLength(1000);

            builder.Property(x => x.MeetingLink)
                   .HasMaxLength(500);

            builder.Property(x => x.Notes)
                   .HasMaxLength(4000);

            builder.Property(x => x.Status)
                   .IsRequired()
                   .HasConversion<int>();

            builder.Property(x => x.Date)
                   .IsRequired();

            builder.Property(x => x.StartTime)
                   .IsRequired();

            builder.Property(x => x.EndTime)
                   .IsRequired();

            builder.HasOne(x => x.Project)
                   .WithMany(x => x.Meetings)
                   .HasForeignKey(x => x.ProjectId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ApplicationUser)
                   .WithMany()
                   .HasForeignKey(x => x.CreatedByUserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.ProjectId, x.Date });
            builder.HasIndex(x => x.CreatedByUserId);
        }
    }
}
