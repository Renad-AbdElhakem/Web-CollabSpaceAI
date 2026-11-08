using CollabSpaceAI.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace CollabSpaceAI.Application.DTOs.Auth
{
    public class ChangeRoleDto
    {
        [Required(ErrorMessage = "Role is required.")]
        [EnumDataType(typeof(UserRole), ErrorMessage = "Role must be Admin, ProjectManager or TeamMember.")]
        public UserRole Role { get; set; }
    }
}