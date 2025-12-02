using Identity.Domain.Enums;

namespace Identity.Application.Dtos.BulkProvisioning;

/// <summary>
/// DTO representing a single row from CSV file
/// </summary>
public class CsvInvitationRow
{
    public string Email { get; set; } = string.Empty;
    public OrganizationRole Role { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? FullName { get; set; }
    public string? ClassId { get; set; }
    public string? ExternalId { get; set; }
    public int RowNumber { get; set; }
    public string? GroupCode { get; set; }

    /// <summary>
    /// Get license type based on role
    /// </summary>
    public string GetLicenseType()
    {
        return Role switch
        {
            OrganizationRole.Student => "Student",
            OrganizationRole.Teacher => "Teacher",
            OrganizationRole.OrganizationAdmin => "OrganizationAdmin",
            _ => throw new InvalidOperationException($"Invalid role for organization user: {Role}")
        };
    }
}
