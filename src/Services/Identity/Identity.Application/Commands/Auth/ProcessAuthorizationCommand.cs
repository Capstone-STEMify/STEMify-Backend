using MediatR;

namespace Identity.Application.Commands.Auth;

public class ProcessAuthorizationCommand : IRequest<AuthorizationResult>
{
	public string? ClientId { get; set; }
	public string? RedirectUri { get; set; }
	public string? ResponseType { get; set; }
	public string? Scope { get; set; }
	public string? State { get; set; }
	public string? CodeChallenge { get; set; }
	public string? CodeChallengeMethod { get; set; }
	public string? Prompt { get; set; }
	public long? MaxAge { get; set; }
	public bool IsAuthenticated { get; set; }
	public string? UserId { get; set; }
	public DateTimeOffset? AuthenticationTime { get; set; }
	public string? RequestPath { get; set; }
	public string? QueryString { get; set; }
	public bool HasFormContentType { get; set; }
	public Dictionary<string, string> FormData { get; set; } = new();
	public Dictionary<string, string> QueryData { get; set; } = new();
}

public class AuthorizationResult
{
	public bool Success { get; set; }
	public string? RedirectUrl { get; set; }
	public string? ErrorCode { get; set; }
	public string? ErrorDescription { get; set; }
	public AuthorizationAction Action { get; set; }
	public Dictionary<string, object> ActionData { get; set; } = new();
}

public enum AuthorizationAction
{
	SignIn,
	Redirect,
	Challenge,
	Forbid,
	Error
}