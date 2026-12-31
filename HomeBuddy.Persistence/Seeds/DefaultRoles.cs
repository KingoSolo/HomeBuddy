using HomeBuddy.Domain.Constant;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace HomeBuddy.Persistence.Seeds
{
    public static class DefaultRoles
    {
        public static List<IdentityRole> IdentityRoleList()
        {
            return new List<IdentityRole>()
            {
                new IdentityRole
                {
                    Id = RoleConstants.Admin,
                    Name = Roles.Admin,
                    NormalizedName = Roles.Admin.ToUpper(),
                    ConcurrencyStamp = "71f781f7-e957-469b-96df-9f2035147a23"
                },
                new IdentityRole
                {
                    Id = RoleConstants.Landlord,
                    Name = Roles.Landlord,
                    NormalizedName = Roles.Landlord.ToUpper(),
                    ConcurrencyStamp = "71f781f7-e957-469b-96df-9f2035147a56"
                },
                new IdentityRole
                {
                    Id = RoleConstants.Tenant,
                    Name = Roles.Tenant,
                    NormalizedName = Roles.Tenant.ToUpper(),
                    ConcurrencyStamp = "71f781f7-e957-469b-96df-9f2035147a87"
                }
            };
        }
    }
}
