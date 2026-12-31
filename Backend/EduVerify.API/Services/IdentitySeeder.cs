
using Microsoft.AspNetCore.Identity;

namespace EduVerify.API.Services;

public static class IdentitySeeder
{
    public static async Task SeedRolesAsync(
        IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        string[] roles =
        {
            "Student",
            "CollegeAdmin",
            "Recruiter",
            "AICTEAdmin"
        };

        foreach (var role in roles)
        {
            bool roleExists = await roleManager.RoleExistsAsync(role);

            if (!roleExists)
            {
                await roleManager.CreateAsync(
                    new IdentityRole(role));
            }
        }
    }
}
