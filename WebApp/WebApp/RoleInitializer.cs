using Microsoft.AspNetCore.Identity;
using WebApp.Constants;

namespace WebApp;

public static class RoleInitializer
{
    public static async Task SeedRolesAsync(RoleManager<IdentityRole<int>> roleManager)
    {
        var roles = new[] { RoleConstants.User, RoleConstants.Admin };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<int>(role));
            }
        }
    }

    public static async Task SeedAdminUserAsync(UserManager<User> userManager)
    {
        var adminUser = await userManager.FindByNameAsync(AdminInfoConstants.UserName);

        if (adminUser == null)
        {
            adminUser = new User
            {
                UserName = AdminInfoConstants.UserName,
                Email = AdminInfoConstants.Email
            };

            var result = await userManager.CreateAsync(adminUser, AdminInfoConstants.Password);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, RoleConstants.Admin);
            }
        }
    }
}