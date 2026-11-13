namespace CollabSpaceAI.Application.DTOs.Profile
{
    public class ProfileDto
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? JobTitle { get; set; }
        public int YearsOfExperience { get; set; }
        public string? Phone { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public string Role { get; set; } = string.Empty;
        public List<UserTeamDto> Teams { get; set; } = new();
        public ProfileStatsDto Stats { get; set; } = new();

    }
}
