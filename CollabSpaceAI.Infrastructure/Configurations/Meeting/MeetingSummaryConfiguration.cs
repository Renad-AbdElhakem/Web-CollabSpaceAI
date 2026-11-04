namespace CollabSpaceAI.Infrastructure.Persistence.Configurations.Meetings
{
    public class MeetingSummaryConfiguration : IEntityTypeConfiguration<MeetingSummary>
    {
        public void Configure(EntityTypeBuilder<MeetingSummary> builder)
        {
            builder.ToTable("MeetingSummaries");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Summary)
                   .IsRequired()
                   .HasMaxLength(5000);

            builder.Property(x => x.Decisions)
                   .HasMaxLength(3000);

            builder.Property(x => x.NextSteps)
                   .HasMaxLength(3000);

            builder.Property(x => x.Risks)
                   .HasMaxLength(3000);

            builder.Property(x => x.ActionItems)
                   .HasMaxLength(3000);

            builder.Property(x => x.CreateAt)
                   .IsRequired();

            builder.HasOne(x => x.Meeting)
                   .WithOne(x => x.MeetingSummary)
                   .HasForeignKey<MeetingSummary>(x => x.MeetingId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.MeetingId)
                   .IsUnique();
        }
    }
}
