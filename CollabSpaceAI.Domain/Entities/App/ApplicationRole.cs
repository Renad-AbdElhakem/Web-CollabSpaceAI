using Microsoft.AspNetCore.Identity;
namespace CollabSpaceAI.Domain.Entities.App
{
    public class ApplicationRole : IdentityRole<Guid>
    {
        public ApplicationRole() { }
        public ApplicationRole(string roleName) : base(roleName) { }
    }
}