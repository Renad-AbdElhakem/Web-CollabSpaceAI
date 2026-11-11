using System.ComponentModel.DataAnnotations;

namespace CollabSpaceAI.Application.DTOs.Teams
{
    public class CreateTeamDto
    {
        [Required(ErrorMessage = "Team name is required.")]
        [MaxLength(150, ErrorMessage = "Team name cannot exceed 150 characters.")]
        public string Name { get; set; } = null!;

        [MaxLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string? Description { get; set; }
    }

    public class UpdateTeamDto
    {
        [Required(ErrorMessage = "Team name is required.")]
        [MaxLength(150, ErrorMessage = "Team name cannot exceed 150 characters.")]
        public string Name { get; set; } = null!;

        [MaxLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string? Description { get; set; }
    }

    public class AddTeamMemberDto
    {
        [Required(ErrorMessage = "User ID is required.")]
        public string UserId { get; set; } = null!;
    }

    public class TeamResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public int MembersCount { get; set; }
        public List<TeamMemberResponseDto> Members { get; set; } = new();
    }

    public class TeamMemberResponseDto
    {
        public string UserId { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string? Email { get; set; }
        public string? JobTitle { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public DateTime JoinedAt { get; set; }
    }
}
