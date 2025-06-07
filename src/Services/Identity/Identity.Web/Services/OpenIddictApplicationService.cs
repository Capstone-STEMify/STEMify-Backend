using Identity.Application.Common.Interfaces;
using Identity.Application.Commands.Auth;
using Identity.Infrastructor.Identity;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using System.Collections.Immutable;
using System.Security.Claims;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Identity.Web.Services;

public class OpenIddictApplicationService : IOpenIddictApplicationService
{
	private readonly IOpenIddictApplicationManager _applicationManager;
	private readonly IOpenIddictAuthorizationManager _authorizationManager;
	private readonly IOpenIddictScopeManager _scopeManager;
	private readonly SignInManager<ApplicationUser> _signInManager;
	private readonly UserManager<ApplicationUser> _userManager;
	private readonly IHttpContextAccessor _httpContextAccessor;

	public OpenIddictApplicationService(
		IOpenIddictApplicationManager applicationManager,
		IOpenIddictAuthorizationManager authorizationManager,
		IOpenIddictScopeManager scopeManager,
		SignInManager<ApplicationUser> signInManager,
		UserManager<ApplicationUser> userManager,
		IHttpContextAccessor httpContextAccessor)
	{
		_applicationManager = applicationManager;
		_authorizationManager = authorizationManager;
		_scopeManager = scopeManager;
		_signInManager = signInManager;
		_userManager = userManager;
		_httpContextAccessor = httpContextAccessor;
	}

	public async Task<AuthorizationResult> ProcessAuthorizationAsync(ProcessAuthorizationCommand command)
	{
		var httpContext = _httpContextAccessor.HttpContext!;
		var request = httpContext.GetOpenIddictServerRequest() ??
			throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

		// Check if user is authenticated
		if (!command.IsAuthenticated || string.IsNullOrEmpty(command.UserId))
		{
			if (request.HasPromptValue(PromptValues.None))
			{
				return new AuthorizationResult
				{
					Success = false,
					Action = AuthorizationAction.Forbid,
					ErrorCode = Errors.LoginRequired,
					ErrorDescription = "The user is not logged in."
				};
			}

			var returnUrl = Uri.EscapeDataString(command.RequestPath + command.QueryString);
			return new AuthorizationResult
			{
				Success = false,
				Action = AuthorizationAction.Challenge,
				RedirectUrl = $"/Account/Login?returnUrl={returnUrl}"
			};
		}

		// Check if authentication is too old
		if (request.MaxAge != null && command.AuthenticationTime.HasValue &&
			DateTimeOffset.UtcNow - command.AuthenticationTime.Value > TimeSpan.FromSeconds(request.MaxAge.Value))
		{
			if (request.HasPromptValue(PromptValues.None))
			{
				return new AuthorizationResult
				{
					Success = false,
					Action = AuthorizationAction.Forbid,
					ErrorCode = Errors.LoginRequired,
					ErrorDescription = "The user is not logged in."
				};
			}

			var returnUrl = Uri.EscapeDataString(command.RequestPath + command.QueryString);
			return new AuthorizationResult
			{
				Success = false,
				Action = AuthorizationAction.Challenge,
				RedirectUrl = $"/Account/Login?returnUrl={returnUrl}"
			};
		}

		// Get user and application
		var user = await _userManager.FindByIdAsync(command.UserId);
		if (user == null)
		{
			return new AuthorizationResult
			{
				Success = false,
				Action = AuthorizationAction.Error,
				ErrorCode = Errors.InvalidRequest,
				ErrorDescription = "The user details cannot be retrieved."
			};
		}

		var application = await _applicationManager.FindByClientIdAsync(request.ClientId);
		if (application == null)
		{
			return new AuthorizationResult
			{
				Success = false,
				Action = AuthorizationAction.Error,
				ErrorCode = Errors.InvalidClient,
				ErrorDescription = "Details concerning the calling client application cannot be found."
			};
		}

		// Check authorizations
		var authorizations = new List<object>();
		await foreach (var authorization in _authorizationManager.FindAsync(
			subject: command.UserId,
			client: await _applicationManager.GetIdAsync(application),
			status: Statuses.Valid,
			type: AuthorizationTypes.Permanent,
			scopes: request.GetScopes()))
		{
			authorizations.Add(authorization);
		}

		var consentType = await _applicationManager.GetConsentTypeAsync(application);

		// Handle different consent types
		switch (consentType)
		{
			case ConsentTypes.External when !authorizations.Any():
				return new AuthorizationResult
				{
					Success = false,
					Action = AuthorizationAction.Forbid,
					ErrorCode = Errors.ConsentRequired,
					ErrorDescription = "The logged in user is not allowed to access this client application."
				};

			case ConsentTypes.Explicit when request.HasPromptValue(PromptValues.None):
			case ConsentTypes.Systematic when request.HasPromptValue(PromptValues.None):
				return new AuthorizationResult
				{
					Success = false,
					Action = AuthorizationAction.Forbid,
					ErrorCode = Errors.ConsentRequired,
					ErrorDescription = "Interactive user consent is required."
				};

			case ConsentTypes.Implicit:
			case ConsentTypes.External when authorizations.Any():
			case ConsentTypes.Explicit when authorizations.Any() && !request.HasPromptValue(PromptValues.Consent):
				// Create principal and sign in
				var principal = await _signInManager.CreateUserPrincipalAsync(user);

				if (!principal.HasClaim(Claims.Subject))
				{
					principal.SetClaim(Claims.Subject, command.UserId);
				}

				principal.SetScopes(request.GetScopes());

				var resources = new List<string>();
				await foreach (var resource in _scopeManager.ListResourcesAsync(principal.GetScopes()))
				{
					resources.Add(resource);
				}
				principal.SetResources(resources);

				var authorization = authorizations.LastOrDefault();
				authorization ??= await _authorizationManager.CreateAsync(
					principal: principal,
					subject: command.UserId,
					client: await _applicationManager.GetIdAsync(application),
					type: AuthorizationTypes.Permanent,
					scopes: principal.GetScopes());

				principal.SetAuthorizationId(await _authorizationManager.GetIdAsync(authorization));

				foreach (var claim in principal.Claims)
				{
					claim.SetDestinations(GetDestinations(claim.Type, principal));
				}

				return new AuthorizationResult
				{
					Success = true,
					Action = AuthorizationAction.SignIn,
					ActionData = new Dictionary<string, object>
					{
						["principal"] = principal,
						["scheme"] = OpenIddictServerAspNetCoreDefaults.AuthenticationScheme
					}
				};

			default:
				var returnUrl = Uri.EscapeDataString(command.RequestPath + command.QueryString);
				return new AuthorizationResult
				{
					Success = false,
					Action = AuthorizationAction.Redirect,
					RedirectUrl = $"/Account/Login?returnUrl={returnUrl}"
				};
		}
	}

	public async Task<TokenExchangeResult> ProcessTokenExchangeAsync(ProcessTokenExchangeCommand command)
	{
		var httpContext = _httpContextAccessor.HttpContext!;
		var request = httpContext.GetOpenIddictServerRequest() ??
			throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

		switch (command.GrantType)
		{
			case GrantTypes.ClientCredentials:
				return await ProcessClientCredentialsGrant(command);

			case GrantTypes.AuthorizationCode:
				return await ProcessAuthorizationCodeGrant(command);

			case GrantTypes.RefreshToken:
				return await ProcessRefreshTokenGrant(command);

			case GrantTypes.Password:
				return await ProcessPasswordGrant(command);

			default:
				return new TokenExchangeResult
				{
					Success = false,
					Action = TokenAction.Error,
					ErrorCode = Errors.UnsupportedGrantType,
					ErrorDescription = "The specified grant type is not supported."
				};
		}
	}

	private async Task<TokenExchangeResult> ProcessClientCredentialsGrant(ProcessTokenExchangeCommand command)
	{
		var application = await _applicationManager.FindByClientIdAsync(command.ClientId);
		if (application == null)
		{
			return new TokenExchangeResult
			{
				Success = false,
				Action = TokenAction.Error,
				ErrorCode = Errors.InvalidClient,
				ErrorDescription = "The application cannot be found."
			};
		}

		var identity = new ClaimsIdentity(
			authenticationType: TokenValidationParameters.DefaultAuthenticationType,
			nameType: Claims.Name,
			roleType: Claims.Role);

		identity.SetClaim(Claims.Subject, await _applicationManager.GetClientIdAsync(application));
		identity.SetClaim(Claims.Name, await _applicationManager.GetDisplayNameAsync(application));

		identity.SetDestinations(static claim => claim.Type switch
		{
			Claims.Name or Claims.Subject => ImmutableArray.Create(Destinations.AccessToken),
			_ => ImmutableArray<string>.Empty
		});

		return new TokenExchangeResult
		{
			Success = true,
			Action = TokenAction.SignIn,
			ActionData = new Dictionary<string, object>
			{
				["principal"] = new ClaimsPrincipal(identity),
				["scheme"] = OpenIddictServerAspNetCoreDefaults.AuthenticationScheme
			}
		};
	}

	private async Task<TokenExchangeResult> ProcessAuthorizationCodeGrant(ProcessTokenExchangeCommand command)
	{
		var httpContext = _httpContextAccessor.HttpContext!;
		var result = await httpContext.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

		var user = await _userManager.FindByIdAsync(result.Principal?.GetClaim(Claims.Subject) ?? string.Empty);
		if (user == null)
		{
			return new TokenExchangeResult
			{
				Success = false,
				Action = TokenAction.Forbid,
				ErrorCode = Errors.InvalidGrant,
				ErrorDescription = "The token is no longer valid."
			};
		}

		if (!await _signInManager.CanSignInAsync(user))
		{
			return new TokenExchangeResult
			{
				Success = false,
				Action = TokenAction.Forbid,
				ErrorCode = Errors.InvalidGrant,
				ErrorDescription = "The user is no longer allowed to sign in."
			};
		}

		var principal = await _signInManager.CreateUserPrincipalAsync(user);
		var userId = await _userManager.GetUserIdAsync(user);

		if (!principal.HasClaim(Claims.Subject))
		{
			principal.SetClaim(Claims.Subject, userId);
		}

		foreach (var claim in principal.Claims)
		{
			claim.SetDestinations(GetDestinations(claim.Type, principal));
		}

		return new TokenExchangeResult
		{
			Success = true,
			Action = TokenAction.SignIn,
			ActionData = new Dictionary<string, object>
			{
				["principal"] = principal,
				["scheme"] = OpenIddictServerAspNetCoreDefaults.AuthenticationScheme
			}
		};
	}

	private async Task<TokenExchangeResult> ProcessRefreshTokenGrant(ProcessTokenExchangeCommand command)
	{
		var httpContext = _httpContextAccessor.HttpContext!;
		var result = await httpContext.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

		var user = await _userManager.FindByIdAsync(result.Principal?.GetClaim(Claims.Subject) ?? string.Empty);
		if (user == null)
		{
			return new TokenExchangeResult
			{
				Success = false,
				Action = TokenAction.Forbid,
				ErrorCode = Errors.InvalidGrant,
				ErrorDescription = "The refresh token is no longer valid."
			};
		}

		if (!await _signInManager.CanSignInAsync(user))
		{
			return new TokenExchangeResult
			{
				Success = false,
				Action = TokenAction.Forbid,
				ErrorCode = Errors.InvalidGrant,
				ErrorDescription = "The user is no longer allowed to sign in."
			};
		}

		var principal = await _signInManager.CreateUserPrincipalAsync(user);
		var userId = await _userManager.GetUserIdAsync(user);

		if (!principal.HasClaim(Claims.Subject))
		{
			principal.SetClaim(Claims.Subject, userId);
		}

		foreach (var claim in principal.Claims)
		{
			claim.SetDestinations(GetDestinations(claim.Type, principal));
		}

		return new TokenExchangeResult
		{
			Success = true,
			Action = TokenAction.SignIn,
			ActionData = new Dictionary<string, object>
			{
				["principal"] = principal,
				["scheme"] = OpenIddictServerAspNetCoreDefaults.AuthenticationScheme
			}
		};
	}

	private async Task<TokenExchangeResult> ProcessPasswordGrant(ProcessTokenExchangeCommand command)
	{
		var user = await _userManager.FindByEmailAsync(command.Username);
		if (user == null)
		{
			return new TokenExchangeResult
			{
				Success = false,
				Action = TokenAction.Forbid,
				ErrorCode = Errors.InvalidGrant,
				ErrorDescription = "The username/password couple is invalid."
			};
		}

		var result = await _signInManager.CheckPasswordSignInAsync(user, command.Password, lockoutOnFailure: false);
		if (!result.Succeeded)
		{
			return new TokenExchangeResult
			{
				Success = false,
				Action = TokenAction.Forbid,
				ErrorCode = Errors.InvalidGrant,
				ErrorDescription = "The username/password couple is invalid."
			};
		}

		var principal = await _signInManager.CreateUserPrincipalAsync(user);
		var userId = await _userManager.GetUserIdAsync(user);

		if (!principal.HasClaim(Claims.Subject))
		{
			principal.SetClaim(Claims.Subject, userId);
		}

		var httpContext = _httpContextAccessor.HttpContext!;
		var request = httpContext.GetOpenIddictServerRequest()!;

		principal.SetScopes(request.GetScopes());

		var resources = new List<string>();
		await foreach (var resource in _scopeManager.ListResourcesAsync(principal.GetScopes()))
		{
			resources.Add(resource);
		}
		principal.SetResources(resources);

		foreach (var claim in principal.Claims)
		{
			claim.SetDestinations(GetDestinations(claim.Type, principal));
		}

		return new TokenExchangeResult
		{
			Success = true,
			Action = TokenAction.SignIn,
			ActionData = new Dictionary<string, object>
			{
				["principal"] = principal,
				["scheme"] = OpenIddictServerAspNetCoreDefaults.AuthenticationScheme
			}
		};
	}

	private static IEnumerable<string> GetDestinations(string claimType, ClaimsPrincipal principal)
	{
		switch (claimType)
		{
			case Claims.Name:
				yield return Destinations.AccessToken;
				if (principal.HasScope(Scopes.Profile))
					yield return Destinations.IdentityToken;
				yield break;

			case Claims.Email:
				yield return Destinations.AccessToken;
				if (principal.HasScope(Scopes.Email))
					yield return Destinations.IdentityToken;
				yield break;

			case Claims.Role:
				yield return Destinations.AccessToken;
				if (principal.HasScope(Scopes.Roles))
					yield return Destinations.IdentityToken;
				yield break;

			case "AspNet.Identity.SecurityStamp":
				yield break;

			default:
				yield return Destinations.AccessToken;
				yield break;
		}
	}
}