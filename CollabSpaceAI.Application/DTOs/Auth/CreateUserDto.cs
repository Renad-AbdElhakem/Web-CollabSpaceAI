using CollabSpaceAI.Domain.Enums;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CollabSpaceAI.Application.DTOs.Users
{
    public class CreateUserDto
    {
        [Required(ErrorMessage = "User name is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "User name must be between 3 and 50 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9._-]+$", ErrorMessage = "User name can contain only letters, numbers, '.', '_' and '-' (no spaces).")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Email format is invalid.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        public string Password { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Job title must not exceed 100 characters.")]
        public string? JobTitle { get; set; }

        [Range(0, 60, ErrorMessage = "Years of experience must be between 0 and 60.")]
        public int YearsOfExperience { get; set; }

        [EnumDataType(typeof(UserRole), ErrorMessage = "Role must be ProjectManager or TeamMember.")]
        [DefaultValue(UserRole.TeamMember)]
        public UserRole Role { get; set; } = UserRole.TeamMember;
    }
}