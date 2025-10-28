using System.ComponentModel;

namespace Identity.Domain.Enums;

/// <summary>
/// Represents the role of a user within an organization 
/// </summary>
public enum OrganizationRole
{
    [Description("Member")]
    Member = 1,

    [Description("Admin")]
    Admin = 2,

    [Description("Owner")]
    Owner = 3,
}