namespace Identity.Application.DTOs.Auth;

public class TokenResponseDto
{
	public string AccessToken { get; set; } = string.Empty;
	public string TokenType { get; set; } = "Bearer";
	public int ExpiresIn { get; set; }
	public string? RefreshToken { get; set; }
	public string? IdToken { get; set; }
	public string? Scope { get; set; }
}