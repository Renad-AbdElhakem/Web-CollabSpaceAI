using CollabSpaceAI.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace CollabSpaceAI.Application.DTOs.Auth
{
    public class ChangeRoleDto
    {
        [Required(ErrorMessage = "Role is required.")]
        [EnumDataType(typeof(UserRole), ErrorMessage = "Invalid user role.")]
        public UserRole Role { get; set; }
    }
}