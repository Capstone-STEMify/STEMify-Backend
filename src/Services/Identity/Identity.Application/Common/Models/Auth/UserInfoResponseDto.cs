namespace Identity.Application.Common.Models.Auth;

/// <summary>
/// Response DTO for user info from claims
/// </summary>
public class UserInfoResponseDto
{
    public string Sub { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Name { get; set; }
    public string? GivenName { get; set; }
    public string? FamilyName { get; set; }
    public string? Picture { get; set; }
    public string? PhoneNumber { get; set; }
    public IEnumerable<string> Roles { get; set; } = Array.Empty<string>();

    /// <summary>
    /// Convert to dictionary for OpenIddict response
    /// </summary>
    /// <returns></returns>
    public Dictionary<string, object> ToDictionary()
    {
        var claims = new Dictionary<string, object>
        {
            ["sub"] = Sub
        };

        if (!string.IsNullOrEmpty(Email))
            claims["email"] = Email;

        if (!string.IsNullOrEmpty(Name))
            claims["name"] = Name;

        if (!string.IsNullOrEmpty(GivenName))
            claims["given_name"] = GivenName;

        if (!string.IsNullOrEmpty(FamilyName))
            claims["family_name"] = FamilyName;

        if (!string.IsNullOrEmpty(Picture))
            claims["picture"] = Picture;

        if (!string.IsNullOrEmpty(PhoneNumber))
            claims["phone_number"] = PhoneNumber;

        if (Roles.Any())
            claims["roles"] = Roles;

        return claims;
    }
}