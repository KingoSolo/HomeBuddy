namespace HomeBuddy.Domain.Constant
{
    // Role names, as used in [Authorize(Roles = Roles.Admin)].
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Landlord = "Landlord";
        public const string Tenant = "Tenant";
    }

    // Fixed ids of the seeded role rows. Never change these once a database exists.
    public static class RoleConstants
    {
        public static readonly string Admin = "0b8f7c52-3a1e-4d53-9f0b-6f2a4c1d7e01";
        public static readonly string Landlord = "0b8f7c52-3a1e-4d53-9f0b-6f2a4c1d7e02";
        public static readonly string Tenant = "0b8f7c52-3a1e-4d53-9f0b-6f2a4c1d7e03";
    }
}
