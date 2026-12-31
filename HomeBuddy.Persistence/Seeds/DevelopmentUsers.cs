using HomeBuddy.Domain.Constant;
using HomeBuddy.Domain.Entities;
using HomeBuddy.Domain.Enum;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HomeBuddy.Persistence.Seeds
{
    // Ready-made accounts for development, one per role, so nobody has to sign up.
    // They share the password in user secrets: DevSeed:Password.
    public static class DevelopmentUsers
    {
        // .test addresses can never belong to a real person.
        private static readonly (string UserName, string FirstName, string Email, string RoleName, UserRole Role)[] Accounts =
        {
            ("admin", "Admin", "admin@homebuddy.test", Roles.Admin, UserRole.Admin),
            ("landlord", "Landlord", "landlord@homebuddy.test", Roles.Landlord, UserRole.Landlord),
            ("tenant", "Tenant", "tenant@homebuddy.test", Roles.Tenant, UserRole.Tenant),
        };

        // Safe to run on every start: an account that already exists is left as it is.
        public static async Task SeedAsync(IServiceProvider services, string password)
        {
            var users = services.GetRequiredService<UserManager<User>>();

            foreach (var account in Accounts)
            {
                var user = await users.FindByNameAsync(account.UserName);
                if (user is null)
                {
                    user = new User
                    {
                        UserName = account.UserName,
                        Email = account.Email,
                        EmailConfirmed = true,
                        FirstName = account.FirstName,
                        LastName = "User",
                        DefaultRole = account.Role,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                    };
                    await CheckAsync(users.CreateAsync(user, password));
                }

                if (!await users.IsInRoleAsync(user, account.RoleName))
                {
                    await CheckAsync(users.AddToRoleAsync(user, account.RoleName));
                }
            }
        }

        private static async Task CheckAsync(Task<IdentityResult> operation)
        {
            var result = await operation;
            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Development user setup failed: " +
                    string.Join(" ", result.Errors.Select(e => e.Description)));
            }
        }
    }
}
