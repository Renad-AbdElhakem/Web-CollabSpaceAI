using CollabSpaceAI.Domain.Entities.App;
using CollabSpaceAI.Domain.Entities.Projects;
using CollabSpaceAI.Domain.Entities.Teams;
using CollabSpaceAI.Domain.Entities.Meetings;
using CollabSpaceAI.Domain.Entities.Chat;
using CollabSpaceAI.Domain.Entities.File;
using CollabSpaceAI.Domain.Entities.Logs;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CollabSpaceAI.Infrastructure.DbContext
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            base.OnModelCreating(modelBuilder);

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
    }
}