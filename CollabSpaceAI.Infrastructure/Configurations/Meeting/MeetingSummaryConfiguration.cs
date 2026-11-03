namespace CollabSpaceAI.Infrastructure.Persistence.Configurations.Meetings
{
    public class MeetingSummaryConfiguration : IEntityTypeConfiguration<MeetingSummary>
    {
        public void Configure(EntityTypeBuilder<MeetingSummary> builder)
        {
            builder.ToTable("MeetingSummaries");

            builder.Property(x => x.Summary)
                   .IsRequired()
                   .HasMaxLength(5000);

            builder.Property(x => x.Decisions)
                   .HasMaxLength(3000);

            builder.Property(x => x.NextSteps)
                   .HasMaxLength(3000);

            builder.Property(x => x.Risks)
                   .HasMaxLength(3000);

            builder.HasOne(x => x.Meeting)
                   .WithMany(x => x.Summaries)
                   .HasForeignKey(x => x.MeetingId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.MeetingId);
        }
    }
}
