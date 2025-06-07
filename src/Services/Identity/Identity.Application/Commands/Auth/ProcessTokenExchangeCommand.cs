using MediatR;

namespace Identity.Application.Commands.Auth;

public class ProcessTokenExchangeCommand : IRequest<TokenExchangeResult>
{
	public string GrantType { get; set; } = string.Empty;
	public string? ClientId { get; set; }
	public string? ClientSecret { get; set; }
	public string? Username { get; set; }
	public string? Password { get; set; }
	public string? Code { get; set; }
	public string? RedirectUri { get; set; }
	public string? RefreshToken { get; set; }
	public string? Scope { get; set; }
	public string? CodeVerifier { get; set; }
	public string? AuthenticatedUserId { get; set; }
	public Dictionary<string, string> AdditionalParameters { get; set; } = new();
}

public class TokenExchangeResult
{
	public bool Success { get; set; }
	public string? AccessToken { get; set; }
	public string? RefreshToken { get; set; }
	public string? IdToken { get; set; }
	public string? TokenType { get; set; } = "Bearer";
	public int ExpiresIn { get; set; }
	public string? Scope { get; set; }
	public string? ErrorCode { get; set; }
	public string? ErrorDescription { get; set; }
	public TokenAction Action { get; set; }
	public Dictionary<string, object> ActionData { get; set; } = new();
}

public enum TokenAction
{
	SignIn,
	Forbid,
	Error
}