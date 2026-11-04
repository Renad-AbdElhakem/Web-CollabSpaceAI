namespace CollabSpaceAI.Infrastructure.Persistence.Configurations.Meetings
{
    public class MeetingParticipantConfiguration : IEntityTypeConfiguration<MeetingParticipant>
    {
        public void Configure(EntityTypeBuilder<MeetingParticipant> builder)
        {
            builder.ToTable("MeetingParticipants");

            // Composite Primary Key
            builder.HasKey(x => new { x.MeetingId, x.UserId });

            builder.HasOne(x => x.Meeting)
                   .WithMany(x => x.Participants)
                   .HasForeignKey(x => x.MeetingId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.User)
                   .WithMany(x => x.MeetingParticipations)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.UserId);
        }
    }
}
