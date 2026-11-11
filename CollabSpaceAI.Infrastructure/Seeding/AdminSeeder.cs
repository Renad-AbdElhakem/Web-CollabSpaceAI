using CollabSpaceAI.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace CollabSpaceAI.Infrastructure.Seeding
{
    public class AdminSeeder
    {
        private readonly UserManager<ApplicationUser> userManager;

        public AdminSeeder(UserManager<ApplicationUser> _userManager)
        {
            userManager = _userManager;
        }

        public async Task SeedAsync()
        {
            const string adminEmail = "admin@collabspace.com";
            const string adminUserName = "admin";
            const string adminPassword = "Admin@12345";

            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminUserName,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    Role = UserRole.Admin,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedBy = "system"
                };

                var result = await userManager.CreateAsync(admin, adminPassword);

                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Admin creation failed: {errors}");
                }
            }
        }
    }
}