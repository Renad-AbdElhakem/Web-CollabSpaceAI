using System.ComponentModel.DataAnnotations;

namespace CollabSpaceAI.Application.DTOs.Profile
{
    public class UpdateProfileDto
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Full name must be between 3 and 150 characters.")]
        [RegularExpression(@"^[^\s]+(?: [^\s]+)*$", ErrorMessage = "Full name cannot start or end with spaces or contain consecutive spaces.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "User name is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "User name must be between 3 and 50 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9._-]+$", ErrorMessage = "User name can contain only letters, numbers, '.', '_' and '-' (no spaces).")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Email format is invalid.")]
        public string Email { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Job title must not exceed 100 characters.")]
        public string? JobTitle { get; set; }

        [Range(0, 60, ErrorMessage = "Years of experience must be between 0 and 60.")]
        public int YearsOfExperience { get; set; }

        [Phone(ErrorMessage = "Phone number is invalid.")]
        public string? PhoneNumber { get; set; }

        [Url(ErrorMessage = "Profile picture URL is invalid.")]
        [StringLength(500, ErrorMessage = "Profile picture URL must not exceed 500 characters.")]
        public string? ProfilePictureUrl { get; set; }
    }
}
