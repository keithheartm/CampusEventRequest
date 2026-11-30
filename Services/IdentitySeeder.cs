
using CampusEventRequest.Models;
using Microsoft.AspNetCore.Identity;

namespace CampusEventRequest.Services
{
    public class IdentitySeeder
    {
        public static async Task SeedRolesAndAdminAsync(
            IServiceProvider serviceProvider,
            IConfiguration configuration)
        {
            using var scope = serviceProvider.CreateScope();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            // Create the three application roles.
                string[] roles =
                {
                    RoleNames.Administrator,
                    RoleNames.SAOPersonnel,
                    RoleNames.Student
                };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var roleResult = await roleManager.CreateAsync(
                        new IdentityRole(role)
                    );

                    if (!roleResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                            "Could not create role: " + role
                        );
                    }
                }
            }

            // Read administrator credentials from User Secrets.
            var adminEmail = configuration["AdminSetup:Email"];
            var adminPassword = configuration["AdminSetup:Password"];

            // Skip administrator setup if credentials are absent.
            if (string.IsNullOrWhiteSpace(adminEmail) &&
                string.IsNullOrWhiteSpace(adminPassword))
            {
                return;
            }

            // Validate administrator credentials.
            if (string.IsNullOrWhiteSpace(adminEmail) ||
                string.IsNullOrWhiteSpace(adminPassword))
            {
                throw new InvalidOperationException(
                    "Both administrator email and password must be configured."
                );
            }

            // Check whether the administrator already exists.
            var existingUser = await userManager.FindByEmailAsync(
                adminEmail
            );

            if (existingUser != null)
            {
                if (await userManager.IsInRoleAsync(
                    existingUser, "Administrator"))
                {
                    return;
                }

                throw new InvalidOperationException(
                    "The configured administrator email already belongs " +
                    "to an account that is not an Administrator. " +
                    "Choose a different email for the initial setup."
                );
            }

            // Create the initial administrator account.
            var adminUser = new ApplicationUser
            {
                FirstName = "System",
                LastName = "Administrator",
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(
                adminUser,
                adminPassword
            );

            if (!createResult.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    createResult.Errors.Select(
                        error => error.Description
                    )
                );

                throw new InvalidOperationException(
                    "Administrator account creation failed: " + errors
                );
            }

            // Assign the Administrator role.
            var roleResultForAdmin = await userManager.AddToRoleAsync(
                adminUser,
                "Administrator"
            );

            if (!roleResultForAdmin.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    roleResultForAdmin.Errors.Select(
                        error => error.Description
                    )
                );

                throw new InvalidOperationException(
                    "Administrator role assignment failed: " + errors
                );
            }

            Console.WriteLine(
                "Administrator account created successfully."
            );
        }
    }
}
