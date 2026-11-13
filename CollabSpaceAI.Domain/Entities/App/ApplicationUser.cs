using Microsoft.AspNetCore.Identity;
namespace CollabSpaceAI.Domain.Entities.App
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string? JobTitle { get; set; }
        public int YearsOfExperience { get; set; }
        public UserRole Role { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public string? RefreshToken { get; set; } = string.Empty;
        public DateTime? RefreshTokenExpireTime { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get; set; }
        public bool IsDeleted { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public ICollection<TaskItem> TaskItems { get; set; } = new List<TaskItem>();
        public ICollection<TeamMember> TeamMembers { get; set; } = new List<TeamMember>();
        public ICollection<MeetingParticipant> MeetingParticipations { get; set; } = new List<MeetingParticipant>();
        public ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();
      
       
    }
}
