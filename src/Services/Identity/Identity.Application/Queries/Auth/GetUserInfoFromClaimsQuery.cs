using Identity.Application.DTOs.Auth;
using MediatR;

namespace Identity.Application.Queries.Auth;

public class GetUserInfoFromClaimsQuery : IRequest<UserInfoResponseDto>
{
	public string SubjectId { get; set; } = string.Empty;
	public IEnumerable<string> Scopes { get; set; } = Array.Empty<string>();
}

public class UserInfoResponseDto
{
	public string Sub { get; set; } = string.Empty;
	public string? Email { get; set; }
	public bool? EmailVerified { get; set; }
	public string? Name { get; set; }
	public string? PreferredUsername { get; set; }
	public string? PhoneNumber { get; set; }
	public bool? PhoneNumberVerified { get; set; }
	public IEnumerable<string>? Roles { get; set; }

	// Convert to dictionary for JSON response
	public Dictionary<string, object> ToDictionary()
	{
		var claims = new Dictionary<string, object>(StringComparer.Ordinal)
		{
			["sub"] = Sub
		};

		if (!string.IsNullOrEmpty(Email))
		{
			claims["email"] = Email;
			if (EmailVerified.HasValue)
				claims["email_verified"] = EmailVerified.Value;
		}

		if (!string.IsNullOrEmpty(Name))
		{
			claims["name"] = Name;
		}

		if (!string.IsNullOrEmpty(PreferredUsername))
		{
			claims["preferred_username"] = PreferredUsername;
		}

		if (!string.IsNullOrEmpty(PhoneNumber))
		{
			claims["phone_number"] = PhoneNumber;
			if (PhoneNumberVerified.HasValue)
				claims["phone_number_verified"] = PhoneNumberVerified.Value;
		}

		if (Roles?.Any() == true)
		{
			claims["role"] = Roles;
		}

		return claims;
	}
}