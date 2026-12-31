using HomeBuddy.Domain.Constant;
using HomeBuddy.Domain.Entities;
using HomeBuddy.Domain.Enum;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HomeBuddy.Persistence.Seeds
{
    // Creates the first admin from settings, so no account or password lives in the code.
    // Set SeedAdmin:UserName, SeedAdmin:Email and SeedAdmin:Password with dotnet user-secrets.
    public static class DefaultAdmin
    {
        public static async Task CreateAsync(IServiceProvider services, IConfiguration configuration)
        {
            var section = configuration.GetSection("SeedAdmin");
            var userName = section["UserName"];
            var email = section["Email"];
            var password = section["Password"];

            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            var userManager = services.GetRequiredService<UserManager<User>>();

            if (await userManager.FindByNameAsync(userName) != null)
            {
                return;
            }

            var admin = new User
            {
                UserName = userName,
                Email = email,
                EmailConfirmed = true,
                FirstName = "HomeBuddy",
                LastName = "Admin",
                DefaultRole = UserRole.Admin,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
            };

            ThrowIfFailed(await userManager.CreateAsync(admin, password));

            var roleResult = await userManager.AddToRoleAsync(admin, Roles.Admin);
            if (!roleResult.Succeeded)
            {
                await userManager.DeleteAsync(admin);
            }
            ThrowIfFailed(roleResult);
        }

        private static void ThrowIfFailed(IdentityResult result)
        {
            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Could not create the first admin: " + string.Join(" ", result.Errors.Select(x => x.Description)));
            }
        }
    }
}
