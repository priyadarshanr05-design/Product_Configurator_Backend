using Microsoft.AspNetCore.Identity;
using Product_Configurator_Backend.Models;

namespace Product_Configurator_Backend.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedRolesAndUsersAsync(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            // Define roles
            string[] roleNames = { "SuperAdmin", "Admin", "App-User", "Guest" };

            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                    Console.WriteLine($"Role created: {roleName}");
                }
            }

            // Define users (with assigned roles)
            var users = new List<(string Email, string Password, string Role, string FullName, string UserType)>
            {
                ("superadmin@visualallies.com", "SuperAdmin@123", "SuperAdmin", "System SuperAdmin", "Internal"),
                ("admin@visualallies.com", "Admin@123", "Admin", "Organization Admin", "Internal"),
                ("appuser@visualallies.com", "AppUser@123", "App-User", "Internal App User", "Internal"),
                ("guestuser@gmail.com", "Guest@123", "Guest", "External Guest", "External")
            };

            // Create users and assign roles
            foreach (var (Email, Password, Role, FullName, UserType) in users)
            {
                var existingUser = await userManager.FindByEmailAsync(Email);
                if (existingUser == null)
                {
                    // Create new user
                    var newUser = new ApplicationUser
                    {
                        UserName = Email,
                        Email = Email,
                        FullName = FullName,
                        EmailConfirmed = true,
                        UserType = UserType,
                        IsGoogleLogin = false,
                        TwoFactorEnabledCustom = false
                    };

                    var result = await userManager.CreateAsync(newUser, Password);
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(newUser, Role);
                        Console.WriteLine($"User created: {Email} → Role: {Role}");
                    }
                    else
                    {
                        Console.WriteLine($"Failed to create {Email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                    }
                }
                else
                {
                    // Ensure user is in correct role even if existed before
                    var roles = await userManager.GetRolesAsync(existingUser);
                    if (!roles.Contains(Role))
                    {
                        await userManager.AddToRoleAsync(existingUser, Role);
                        Console.WriteLine($"Added missing role '{Role}' for user: {Email}");
                    }
                    else
                    {
                        Console.WriteLine($"User already exists: {Email} → Role OK");
                    }
                }
            }

            Console.WriteLine("Identity seeding completed successfully.");
        }
    }
}
