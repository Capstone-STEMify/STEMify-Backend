namespace Identity.Application.Common.Models.Auth;

/// <summary>
/// DTO for user information
/// </summary>
public class UserInfoDto
{
    public string Sub { get; set; } = string.Empty;
    public string? Email { get; set; }
    public bool EmailVerified { get; set; }
    public string? Name { get; set; }
    public string? GivenName { get; set; }
    public string? FamilyName { get; set; }
    public string? Picture { get; set; }
    public string? Locale { get; set; }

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
        {
            claims["email"] = Email;
            claims["email_verified"] = EmailVerified;
        }

        if (!string.IsNullOrEmpty(Name))
            claims["name"] = Name;

        if (!string.IsNullOrEmpty(GivenName))
            claims["given_name"] = GivenName;

        if (!string.IsNullOrEmpty(FamilyName))
            claims["family_name"] = FamilyName;

        if (!string.IsNullOrEmpty(Picture))
            claims["picture"] = Picture;

        if (!string.IsNullOrEmpty(Locale))
            claims["locale"] = Locale;

        return claims;
    }
}