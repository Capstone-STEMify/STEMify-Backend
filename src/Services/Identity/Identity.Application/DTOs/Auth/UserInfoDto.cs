namespace Identity.Application.DTOs.Auth;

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
}