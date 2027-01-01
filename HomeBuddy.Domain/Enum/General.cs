namespace HomeBuddy.Domain.Enum
{
    public enum AccountType
    {
        Settlement = 1,
        Internal = 2,
    }

    public enum AccountStatus
    {
        Active = 1,
        Inactive = 2,
        Frozen = 3,
        Blocked = 4,
    }

    public enum ParticipantStatus
    {
        Active = 1,
        Inactive = 2,
    }

    public enum ParticipantType
    {
        LocalFi = 1,
        HomeBuddyInternal = 2,
        SettlementPartner = 3,
    }

    public enum BasicAuthStatus
    {
        Active = 1,
        Inactive = 2,
    }

    public enum RequestType
    {
        New = 1,
        Edit = 2,
        Delete = 3
    }

    // Populate this enum with the list of events that you want to audit
    public enum AuditEventType
    {
        Account = 1,
        Participant = 2,
        BasicUser = 3,
        User = 4,
        LiquidityTransfer = 5
    }

    public enum UserRole
    {
        Admin = 1,
        Landlord = 2,
        Tenant = 3
    }

    public enum PropertyPurpose
    {
        Rent = 1,
        Sale = 2
    }

    public enum PropertyStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3
    }

    public enum UserStatus
    {
        Active = 1,
        Inactive = 2
    }
}
