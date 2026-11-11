using System.ComponentModel.DataAnnotations;

namespace CollabSpaceAI.Application.DTOs.Auth
{
    public class LoginDto
    {
        [Required(ErrorMessage = "User name or email is required.")]
        public string UserNameOrEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = string.Empty;
    }
}