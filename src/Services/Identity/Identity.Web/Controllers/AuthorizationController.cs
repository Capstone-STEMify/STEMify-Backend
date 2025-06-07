using Identity.Application.Commands.Auth;
using Identity.Application.Queries.Auth;
using MediatR;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using System.Security.Claims;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Identity.Web.Controllers;

[ApiController]
[Route("connect")]
public class AuthorizationController : ControllerBase
{
	private readonly IMediator _mediator;

	public AuthorizationController(IMediator mediator)
	{
		_mediator = mediator;
	}

	[HttpGet("authorize")]
	[HttpPost("authorize")]
	[IgnoreAntiforgeryToken]
	public async Task<IActionResult> Authorize()
	{
		var request = HttpContext.GetOpenIddictServerRequest() ??
			throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

		// Get authentication result
		var authResult = await HttpContext.AuthenticateAsync();

		var command = new ProcessAuthorizationCommand
		{
			ClientId = request.ClientId,
			RedirectUri = request.RedirectUri,
			ResponseType = request.ResponseType,
			Scope = request.Scope,
			State = request.State,
			CodeChallenge = request.CodeChallenge,
			CodeChallengeMethod = request.CodeChallengeMethod,
			Prompt = request.Prompt,
			MaxAge = request.MaxAge,
			IsAuthenticated = authResult.Succeeded,
			UserId = authResult.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value,
			AuthenticationTime = authResult.Properties?.IssuedUtc,
			RequestPath = Request.PathBase + Request.Path,
			QueryString = Request.QueryString.ToString(),
			HasFormContentType = Request.HasFormContentType,
			FormData = Request.HasFormContentType ?
				Request.Form.ToDictionary(x => x.Key, x => x.Value.ToString()) :
				new Dictionary<string, string>(),
			QueryData = Request.Query.ToDictionary(x => x.Key, x => x.Value.ToString())
		};

		var result = await _mediator.Send(command);

		return result.Action switch
		{
			AuthorizationAction.SignIn => SignIn(
				(ClaimsPrincipal)result.ActionData["principal"],
				(string)result.ActionData["scheme"]),
			AuthorizationAction.Challenge => Challenge(
				authenticationSchemes: Microsoft.AspNetCore.Identity.IdentityConstants.ApplicationScheme,
				properties: new AuthenticationProperties
				{
					RedirectUri = result.RedirectUrl
				}),
			AuthorizationAction.Redirect => Redirect(result.RedirectUrl!),
			AuthorizationAction.Forbid => Forbid(
				authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
				properties: new AuthenticationProperties(new Dictionary<string, string?>
				{
					[OpenIddictServerAspNetCoreConstants.Properties.Error] = result.ErrorCode,
					[OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = result.ErrorDescription
				})),
			_ => BadRequest(new { error = result.ErrorCode, error_description = result.ErrorDescription })
		};
	}

	[HttpPost("token")]
	[IgnoreAntiforgeryToken]
	[Produces("application/json")]
	public async Task<IActionResult> Exchange()
	{
		var request = HttpContext.GetOpenIddictServerRequest() ??
			throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

		var command = new ProcessTokenExchangeCommand
		{
			GrantType = request.GrantType!,
			ClientId = request.ClientId,
			ClientSecret = request.ClientSecret,
			Username = request.Username,
			Password = request.Password,
			Code = request.Code,
			RedirectUri = request.RedirectUri,
			RefreshToken = request.RefreshToken,
			Scope = request.Scope,
			CodeVerifier = request.CodeVerifier
		};

		// Add any additional parameters
		foreach (var param in request.GetParameters())
		{
			if (!command.AdditionalParameters.ContainsKey(param.Key))
			{
				command.AdditionalParameters[param.Key] = param.Value.ToString() ?? string.Empty;
			}
		}

		var result = await _mediator.Send(command);

		return result.Action switch
		{
			TokenAction.SignIn => SignIn(
				(ClaimsPrincipal)result.ActionData["principal"],
				(string)result.ActionData["scheme"]),
			TokenAction.Forbid => Forbid(
				authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
				properties: new AuthenticationProperties(new Dictionary<string, string?>
				{
					[OpenIddictServerAspNetCoreConstants.Properties.Error] = result.ErrorCode,
					[OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = result.ErrorDescription
				})),
			_ => BadRequest(new { error = result.ErrorCode, error_description = result.ErrorDescription })
		};
	}

	[HttpGet("userinfo")]
	[HttpPost("userinfo")]
	[Authorize(AuthenticationSchemes = OpenIddictServerAspNetCoreDefaults.AuthenticationScheme)]
	[IgnoreAntiforgeryToken]
	[Produces("application/json")]
	public async Task<IActionResult> Userinfo()
	{
		// Extract subject from claims
		var subjectId = User.GetClaim(Claims.Subject);
		if (string.IsNullOrEmpty(subjectId))
		{
			return BadRequest(new
			{
				error = Errors.InvalidToken,
				error_description = "The subject claim is missing from the access token."
			});
		}

		// Extract scopes from the current user
		var scopes = new List<string>();
		if (User.HasScope(Scopes.Email)) scopes.Add("email");
		if (User.HasScope(Scopes.Profile)) scopes.Add("profile");
		if (User.HasScope(Scopes.Phone)) scopes.Add("phone");
		if (User.HasScope(Scopes.Roles)) scopes.Add("roles");

		var query = new GetUserInfoFromClaimsQuery
		{
			SubjectId = subjectId,
			Scopes = scopes
		};

		try
		{
			var result = await _mediator.Send(query);
			return Ok(result.ToDictionary());
		}
		catch (InvalidOperationException ex) when (ex.Message.Contains("User not found"))
		{
			return BadRequest(new
			{
				error = Errors.InvalidToken,
				error_description = "The specified access token is bound to an account that no longer exists."
			});
		}
		catch (InvalidOperationException ex) when (ex.Message.Contains("Subject claim not found"))
		{
			return BadRequest(new
			{
				error = Errors.InvalidToken,
				error_description = "The subject claim is missing from the access token."
			});
		}
	}
}