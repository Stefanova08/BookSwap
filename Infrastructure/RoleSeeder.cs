using BookSwap.Data;
using Microsoft.AspNetCore.Identity;

namespace BookSwap.Infrastructure
{
    public static class RoleSeeder
    {
        public const string AdminRole = "Administrator";
        public const string UserRole = "User";

        private const string AdminEmail = "admin@bookswap.bg";
        private const string AdminPassword = "Admin123";

        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            foreach (var role in new[] { AdminRole, UserRole })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var admin = await userManager.FindByEmailAsync(AdminEmail);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = AdminEmail,
                    Email = AdminEmail,
                    FirstName = "BookSwap",
                    LastName = "Admin",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, AdminPassword);
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Admin seeding failed: " + string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(admin, AdminRole))
            {
                await userManager.AddToRoleAsync(admin, AdminRole);
            }

            foreach (var user in userManager.Users.ToList())
            {
                if (!await userManager.IsInRoleAsync(user, UserRole))
                {
                    await userManager.AddToRoleAsync(user, UserRole);
                }
            }
        }
    }
}
