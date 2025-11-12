namespace Identity.Domain.Constants;

/// <summary>
/// Domain constants for seed data - Clean Architecture compliant
/// These are business rules and default values that belong to the domain
/// </summary>
public static class SeedDataConstants
{
    /// <summary>
    /// Default system roles that must exist
    /// These are business requirements defined in the domain
    /// </summary>
    public static class DefaultRoles
    {
        public const string Student = "Student";
        public const string Teacher = "Teacher";
        public const string Staff = "Staff";
        public const string Admin = "Admin";
        public const string OrganizationAdmin = "OrganizationAdmin";
        public static IEnumerable<string> All => new[] { Student, Teacher, Staff, Admin, OrganizationAdmin };
    }

    /// <summary>
    /// Default users that should exist in the system
    /// </summary>
    public static class DefaultUsers
    {
        public static readonly UserSeedData Administrator = new(
            Email: "admin@stemify.com",
            Password: "Admin123!",
            Role: "Admin",
            IsSystem: true
        );

        public static readonly UserSeedData DefaultTeacher = new(
            Email: "teacher@stemify.com",
            Password: "Teacher123!",
            Role: "Teacher",
            IsSystem: true
        );

        public static readonly UserSeedData DefaultStudent = new(
            Email: "student@stemify.com",
            Password: "Student123!",
            Role: "Student",
            IsSystem: true
        );

        public static readonly UserSeedData DefaultStaff = new(
            Email: "staff@stemify.com",
            Password: "Staff123!",
            Role: "Staff",
            IsSystem: true
        );

        public static IEnumerable<UserSeedData> All =>
            new[] { Administrator, DefaultTeacher, DefaultStudent, DefaultStaff };
    }

    /// <summary>
    /// Default users that should exist in the system
    /// </summary>
    public static class DefaultUsersV2
    {
        public static readonly UserSeedDataV2 Administrator = new(
            Id: "0576cb54-72b7-487d-83de-74e3e78c1050",
            Email: "admin@stemify.com",
            Password: "Admin123!",
            Role: "Admin",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 DefaultTeacher = new(
            Id: "0874973b-6fe5-427f-83e1-703780aa0bd5",
            Email: "teacher@stemify.com",
            Password: "Teacher123!",
            Role: "Teacher",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 DefaultStudent = new(
            Id: "ab6ffd2c-bab9-4f4a-ad46-b34179655b35",
            Email: "student@stemify.com",
            Password: "Student123!",
            Role: "Student",
            IsSystem: true
        );

        public static readonly UserSeedDataV2 DefaultStaff = new(
            Id: "bf2a1b93-5417-4214-8aac-840ac13a64bd",
            Email: "staff@stemify.com",
            Password: "Staff123!",
            Role: "Staff",
            IsSystem: true
        );
         public static readonly UserSeedDataV2 DefaultOrganizationAdmin = new(
            Id: Guid.NewGuid().ToString(),
            Email: "organizationadmin@stemify.com",
            Password: "OrganizationAdmin123!",
            Role: "OrganizationAdmin",
            IsSystem: true
        );
        

        public static IEnumerable<UserSeedDataV2> All =>
            new[] { Administrator, DefaultTeacher, DefaultStudent, DefaultStaff, DefaultOrganizationAdmin };
    }

    /// <summary>
    /// OAuth/OpenIddict default configuration
    /// </summary>
    public static class OAuth
    {
        public static readonly string[] DefaultScopes =
        {
            "openid",
            "profile",
            "email",
            "roles",
            "stemify-api",
        };

        public static readonly ApplicationSeedData[] DefaultApplications =
        {
            new(
                Name: "STEMify Web Client",
                ClientId: "stemify-web",
                Type: "public",
                RedirectUris: new[] { "https://localhost:3000/api/auth/callback/oidc" },
                PostLogoutRedirectUris: new[] { "https://localhost:3000/" }
            ),
            new(
                Name: "STEMify Web Client Production",
                ClientId: "stemify-web-production",
                Type: "public",
                RedirectUris: new[] { "https://www.stemifi.com/api/auth/callback/oidc" },
                PostLogoutRedirectUris: new[] { "https://www.stemifi.com/" }
            ),
            new(
                Name: "STEMify Mobile App",
                ClientId: "stemify-mobile",
                Type: "public",
                RedirectUris: new[] { "stemify://auth/callback" },
                PostLogoutRedirectUris: new[] { "stemify://logout" }
            ),
            new(
                Name: "STEMify API Client",
                ClientId: "stemify-api",
                Type: "confidential",
                RedirectUris: new[] { "https://localhost:7002/signin-oidc" },
                PostLogoutRedirectUris: new[] { "https://localhost:7002/signout-oidc" }
            ),
        };
    }
}

/// <summary>
/// Value object for user seed data
/// Immutable and contains validation rules
/// </summary>
/// <param name="Email">User email address</param>
/// <param name="Password">Default password</param>
/// <param name="Role">User role</param>
/// <param name="IsSystem">Whether this is a system-generated user</param>
public record UserSeedData(string Email, string Password, string Role, bool IsSystem = false)
{
    /// <summary>
    /// Validate seed data according to domain rules
    /// </summary>
    public bool IsValid()
    {
        return !string.IsNullOrEmpty(Email)
            && Email.Contains('@')
            && !string.IsNullOrEmpty(Password)
            && Password.Length >= 8
            && !string.IsNullOrEmpty(Role);
    }

    /// <summary>
    /// Get display name for logging
    /// </summary>
    public string DisplayName => $"{Role} ({Email})";
}

/// <summary>
/// Value object for user seed data
/// Immutable and contains validation rules
/// </summary>
/// <param name="Id">User Id</param>
/// <param name="Email">User email address</param>
/// <param name="Password">Default password</param>
/// <param name="Role">User role</param>
/// <param name="IsSystem">Whether this is a system-generated user</param>
public record UserSeedDataV2(string Id, string Email, string Password, string Role, bool IsSystem = false)
{
    /// <summary>
    /// Validate seed data according to domain rules
    /// </summary>
    public bool IsValid()
    {
        return !string.IsNullOrEmpty(Email)
            && Email.Contains('@')
            && !string.IsNullOrEmpty(Password)
            && Password.Length >= 8
            && !string.IsNullOrEmpty(Role);
    }

    /// <summary>
    /// Get display name for logging
    /// </summary>
    public string DisplayName => $"{Role} ({Email})";
}

/// <summary>
/// Value object for OAuth application seed data
/// </summary>
/// <param name="Name">Application name</param>
/// <param name="ClientId">OAuth client ID</param>
/// <param name="Type">Application type (public/confidential)</param>
/// <param name="RedirectUris">Allowed redirect URIs</param>
/// <param name="PostLogoutRedirectUris">Post-logout redirect URIs</param>
public record ApplicationSeedData(
    string Name,
    string ClientId,
    string Type,
    string[] RedirectUris,
    string[] PostLogoutRedirectUris
);
