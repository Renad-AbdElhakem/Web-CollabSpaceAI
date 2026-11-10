using System.ComponentModel.DataAnnotations;

namespace CollabSpaceAI.Application.DTOs.Auth
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "User name is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "User name must be between 3 and 50 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9._-]+$", ErrorMessage = "User name can contain only letters, numbers, '.', '_' and '-' (no spaces).")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Email format is invalid.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [StringLength(15, MinimumLength = 10, ErrorMessage = "Phone number must be between 10 and 15 characters.")]
        [RegularExpression(@"^\+?[1-9]\d{8,14}$|^0\d{10}$", ErrorMessage = "Please enter a valid phone number with an optional country code.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        public string Password { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Job title must not exceed 100 characters.")]
        public string? JobTitle { get; set; }

        [Range(0, 60, ErrorMessage = "Years of experience must be between 0 and 60.")]
        public int YearsOfExperience { get; set; }

        [Url(ErrorMessage = "Profile picture URL is invalid.")]
        [StringLength(500, ErrorMessage = "Profile picture URL must not exceed 500 characters.")]
        public string? ProfilePictureUrl { get; set; }
    }
}