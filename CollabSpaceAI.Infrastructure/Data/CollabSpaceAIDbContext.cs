using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace CollabSpaceAI.Infrastructure.Data
{
    public class CollabSpaceAIDbContext : IdentityDbContext<ApplicationUser,IdentityRole<Guid>,Guid>
    {
        public CollabSpaceAIDbContext(DbContextOptions<CollabSpaceAIDbContext> options) : base(options)
        { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CollabSpaceAIDbContext).Assembly);
        }

        // Projects
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectTeam> ProjectTeams { get; set; }
        public DbSet<TaskItem> TaskItems { get; set; }

        // Teams
        public DbSet<Team> Teams { get; set; }
        public DbSet<TeamMember> TeamMembers { get; set; }

        // Meetings
        public DbSet<Meeting> Meetings { get; set; }
        public DbSet<MeetingParticipant> MeetingParticipants { get; set; }
        public DbSet<MeetingSummary> MeetingSummaries { get; set; }

        // Chat
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<MessageReadReceipt> MessageReadReceipts { get; set; }

        // Files
        public DbSet<ChatFile> ChatFiles { get; set; }
        public DbSet<ProjectFile> ProjectFiles { get; set; }
        public DbSet<TaskFile> TaskFiles { get; set; }

        // Logs
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
    }
}
    
