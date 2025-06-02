using Identity.Infrastructor.Identity;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using System.Collections.Immutable;
using System.Security.Claims;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Identity.Web.Controllers;

[ApiController]
[Route("connect")]
public class AuthorizationController : ControllerBase
{
	private readonly IOpenIddictApplicationManager _applicationManager;
	private readonly IOpenIddictAuthorizationManager _authorizationManager;
	private readonly IOpenIddictScopeManager _scopeManager;
	private readonly SignInManager<ApplicationUser> _signInManager;
	private readonly UserManager<ApplicationUser> _userManager;

	public AuthorizationController(
		IOpenIddictApplicationManager applicationManager,
		IOpenIddictAuthorizationManager authorizationManager,
		IOpenIddictScopeManager scopeManager,
		SignInManager<ApplicationUser> signInManager,
		UserManager<ApplicationUser> userManager)
	{
		_applicationManager = applicationManager;
		_authorizationManager = authorizationManager;
		_scopeManager = scopeManager;
		_signInManager = signInManager;
		_userManager = userManager;
	}

	[HttpGet("authorize")]
	[HttpPost("authorize")]
	[IgnoreAntiforgeryToken]
	public async Task<IActionResult> Authorize()
	{
		var request = HttpContext.GetOpenIddictServerRequest() ??
			throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

		// Retrieve the user principal stored in the authentication cookie.
		var result = await HttpContext.AuthenticateAsync();

		// If the user principal can't be extracted or the cookie is too old, redirect the user to the login page.
		if (!result.Succeeded || (request.MaxAge != null && result.Properties?.IssuedUtc != null &&
			DateTimeOffset.UtcNow - result.Properties.IssuedUtc > TimeSpan.FromSeconds(request.MaxAge.Value)))
		{
			// If the client application requested promptless authentication,
			// return an error indicating that the user is not logged in.
			if (request.HasPromptValue(PromptValues.None))
			{
				return Forbid(
					authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
					properties: new AuthenticationProperties(new Dictionary<string, string?>
					{
						[OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.LoginRequired,
						[OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = "The user is not logged in."
					}));
			}

			return Challenge(
				authenticationSchemes: IdentityConstants.ApplicationScheme,
				properties: new AuthenticationProperties
				{
					RedirectUri = Request.PathBase + Request.Path + QueryString.Create(
						Request.HasFormContentType ? Request.Form.ToList() : Request.Query.ToList())
				});
		}

		// Retrieve the profile of the logged in user.
		var user = await _userManager.GetUserAsync(result.Principal) ??
			throw new InvalidOperationException("The user details cannot be retrieved.");

		// Retrieve the application details from the database.
		var application = await _applicationManager.FindByClientIdAsync(request.ClientId) ??
			throw new InvalidOperationException("Details concerning the calling client application cannot be found.");

		// Retrieve the permanent authorizations associated with the user and the calling client application.
		var authorizations = new List<object>();
		await foreach (var authorization in _authorizationManager.FindAsync(
			subject: await _userManager.GetUserIdAsync(user),
			client: await _applicationManager.GetIdAsync(application),
			status: Statuses.Valid,
			type: AuthorizationTypes.Permanent,
			scopes: request.GetScopes()))
		{
			authorizations.Add(authorization);
		}

		switch (await _applicationManager.GetConsentTypeAsync(application))
		{
			// If the consent is external (e.g when authorizations are granted by a sysadmin),
			// immediately return an error if no authorization can be found in the database.
			case ConsentTypes.External when !authorizations.Any():
				return Forbid(
					authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
					properties: new AuthenticationProperties(new Dictionary<string, string?>
					{
						[OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.ConsentRequired,
						[OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] =
							"The logged in user is not allowed to access this client application."
					}));

			// If the consent is implicit or if an authorization was found,
			// return an authorization response without displaying the consent form.
			case ConsentTypes.Implicit:
			case ConsentTypes.External when authorizations.Any():
			case ConsentTypes.Explicit when authorizations.Any() && !request.HasPromptValue(PromptValues.Consent):
				var principal = await _signInManager.CreateUserPrincipalAsync(user);

				// Ensure the subject claim is set (required by OpenIddict)
				var userId = await _userManager.GetUserIdAsync(user);
				if (!principal.HasClaim(Claims.Subject))
				{
					principal.SetClaim(Claims.Subject, userId);
				}

				// Note: in this sample, the granted scopes match the requested scope
				// but you may want to allow the user to uncheck specific scopes.
				// For that, simply restrict the list of scopes before calling SetScopes.
				principal.SetScopes(request.GetScopes());

				// Get resources for scopes
				var resources = new List<string>();
				await foreach (var resource in _scopeManager.ListResourcesAsync(principal.GetScopes()))
				{
					resources.Add(resource);
				}
				principal.SetResources(resources);

				// Automatically create a permanent authorization to avoid requiring explicit consent
				// for future authorization or token requests containing the same scopes.
				var authorization = authorizations.LastOrDefault();
				authorization ??= await _authorizationManager.CreateAsync(
					principal: principal,
					subject: userId,
					client: await _applicationManager.GetIdAsync(application),
					type: AuthorizationTypes.Permanent,
					scopes: principal.GetScopes());

				principal.SetAuthorizationId(await _authorizationManager.GetIdAsync(authorization));

				foreach (var claim in principal.Claims)
				{
					claim.SetDestinations(GetDestinations(claim, principal));
				}

				return SignIn(principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

			// At this point, no authorization was found in the database and an error must be returned
			// if the client application specified prompt=none in the authorization request.
			case ConsentTypes.Explicit when request.HasPromptValue(PromptValues.None):
			case ConsentTypes.Systematic when request.HasPromptValue(PromptValues.None):
				return Forbid(
					authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
					properties: new AuthenticationProperties(new Dictionary<string, string?>
					{
						[OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.ConsentRequired,
						[OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] =
							"Interactive user consent is required."
					}));

			// In every other case, render the consent form.
			default:
				return Redirect($"/Account/Login?returnUrl={Uri.EscapeDataString(Request.PathBase + Request.Path + Request.QueryString)}");
		}
	}

	[HttpPost("token")]
	[IgnoreAntiforgeryToken]
	[Produces("application/json")]
	public async Task<IActionResult> Exchange()
	{
		var request = HttpContext.GetOpenIddictServerRequest() ??
			throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

		if (request.IsClientCredentialsGrantType())
		{
			// Note: the client credentials are automatically validated by OpenIddict:
			// if client_id or client_secret are invalid, this action won't be invoked.

			var application = await _applicationManager.FindByClientIdAsync(request.ClientId) ??
				throw new InvalidOperationException("The application cannot be found.");

			// Create a new ClaimsIdentity containing the claims that
			// will be used to create an id_token, a token or a code.
			var identity = new ClaimsIdentity(
				authenticationType: TokenValidationParameters.DefaultAuthenticationType,
				nameType: Claims.Name,
				roleType: Claims.Role);

			// Use the client_id as the subject identifier.
			identity.SetClaim(Claims.Subject, await _applicationManager.GetClientIdAsync(application));
			identity.SetClaim(Claims.Name, await _applicationManager.GetDisplayNameAsync(application));

			identity.SetDestinations(static claim => claim.Type switch
			{
				Claims.Name or Claims.Subject => ImmutableArray.Create(Destinations.AccessToken),
				_ => ImmutableArray<string>.Empty
			});

			return SignIn(new ClaimsPrincipal(identity), OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
		}

		if (request.IsAuthorizationCodeGrantType())
		{
			// Retrieve the claims principal stored in the authorization code.
			var result = await HttpContext.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

			// Retrieve the user profile corresponding to the authorization code.
			var user = await _userManager.FindByIdAsync(result.Principal?.GetClaim(Claims.Subject) ?? string.Empty);
			if (user == null)
			{
				return Forbid(
					authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
					properties: new AuthenticationProperties(new Dictionary<string, string?>
					{
						[OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InvalidGrant,
						[OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = "The token is no longer valid."
					}));
			}

			// Ensure the user is still allowed to sign in.
			if (!await _signInManager.CanSignInAsync(user))
			{
				return Forbid(
					authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
					properties: new AuthenticationProperties(new Dictionary<string, string?>
					{
						[OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InvalidGrant,
						[OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = "The user is no longer allowed to sign in."
					}));
			}

			var principal = await _signInManager.CreateUserPrincipalAsync(user);

			// Ensure the subject claim is set (required by OpenIddict)
			var userId = await _userManager.GetUserIdAsync(user);
			if (!principal.HasClaim(Claims.Subject))
			{
				principal.SetClaim(Claims.Subject, userId);
			}

			foreach (var claim in principal.Claims)
			{
				claim.SetDestinations(GetDestinations(claim, principal));
			}

			return SignIn(principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
		}

		if (request.IsRefreshTokenGrantType())
		{
			// Retrieve the claims principal stored in the refresh token.
			var result = await HttpContext.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

			// Retrieve the user profile corresponding to the refresh token.
			var user = await _userManager.FindByIdAsync(result.Principal?.GetClaim(Claims.Subject) ?? string.Empty);
			if (user == null)
			{
				return Forbid(
					authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
					properties: new AuthenticationProperties(new Dictionary<string, string?>
					{
						[OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InvalidGrant,
						[OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = "The refresh token is no longer valid."
					}));
			}

			// Ensure the user is still allowed to sign in.
			if (!await _signInManager.CanSignInAsync(user))
			{
				return Forbid(
					authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
					properties: new AuthenticationProperties(new Dictionary<string, string?>
					{
						[OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InvalidGrant,
						[OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = "The user is no longer allowed to sign in."
					}));
			}

			var principal = await _signInManager.CreateUserPrincipalAsync(user);

			// Ensure the subject claim is set (required by OpenIddict)
			var userId = await _userManager.GetUserIdAsync(user);
			if (!principal.HasClaim(Claims.Subject))
			{
				principal.SetClaim(Claims.Subject, userId);
			}

			foreach (var claim in principal.Claims)
			{
				claim.SetDestinations(GetDestinations(claim, principal));
			}

			return SignIn(principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
		}

		if (request.IsPasswordGrantType())
		{
			// Validate username/password credentials
			var user = await _userManager.FindByEmailAsync(request.Username);
			if (user == null)
			{
				return Forbid(
					authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
					properties: new AuthenticationProperties(new Dictionary<string, string?>
					{
						[OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InvalidGrant,
						[OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = "The username/password couple is invalid."
					}));
			}

			// Validate the password
			var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: false);
			if (!result.Succeeded)
			{
				return Forbid(
					authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
					properties: new AuthenticationProperties(new Dictionary<string, string?>
					{
						[OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InvalidGrant,
						[OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = "The username/password couple is invalid."
					}));
			}

			// Create a new ClaimsPrincipal containing the claims that will be used to create an id_token, a token or a code.
			var principal = await _signInManager.CreateUserPrincipalAsync(user);

			// Ensure the subject claim is set (required by OpenIddict)
			var userId = await _userManager.GetUserIdAsync(user);
			if (!principal.HasClaim(Claims.Subject))
			{
				principal.SetClaim(Claims.Subject, userId);
			}

			// Set the list of scopes granted to the client application.
			principal.SetScopes(request.GetScopes());

			// Get resources for scopes
			var resources = new List<string>();
			await foreach (var resource in _scopeManager.ListResourcesAsync(principal.GetScopes()))
			{
				resources.Add(resource);
			}
			principal.SetResources(resources);

			foreach (var claim in principal.Claims)
			{
				claim.SetDestinations(GetDestinations(claim, principal));
			}

			return SignIn(principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
		}

		throw new InvalidOperationException("The specified grant type is not supported.");
	}

	[HttpGet("userinfo")]
	[HttpPost("userinfo")]
	[Authorize(AuthenticationSchemes = OpenIddictServerAspNetCoreDefaults.AuthenticationScheme)]
	[IgnoreAntiforgeryToken]
	[Produces("application/json")]
	public async Task<IActionResult> Userinfo()
	{
		var user = await _userManager.FindByIdAsync(User.GetClaim(Claims.Subject)!);
		if (user == null)
		{
			return BadRequest(new
			{
				error = Errors.InvalidToken,
				error_description = "The specified access token is bound to an account that no longer exists."
			});
		}

		var claims = new Dictionary<string, object>(StringComparer.Ordinal)
		{
			// Note: the "sub" claim is a mandatory claim and must be included in the JSON response.
			[Claims.Subject] = await _userManager.GetUserIdAsync(user)
		};

		if (User.HasScope(Scopes.Email))
		{
			claims[Claims.Email] = await _userManager.GetEmailAsync(user) ?? string.Empty;
			claims[Claims.EmailVerified] = await _userManager.IsEmailConfirmedAsync(user);
		}

		if (User.HasScope(Scopes.Profile))
		{
			claims[Claims.Name] = await _userManager.GetUserNameAsync(user) ?? string.Empty;
			claims[Claims.PreferredUsername] = await _userManager.GetUserNameAsync(user) ?? string.Empty;
		}

		if (User.HasScope(Scopes.Phone))
		{
			claims[Claims.PhoneNumber] = await _userManager.GetPhoneNumberAsync(user) ?? string.Empty;
			claims[Claims.PhoneNumberVerified] = await _userManager.IsPhoneNumberConfirmedAsync(user);
		}

		if (User.HasScope(Scopes.Roles))
		{
			claims[Claims.Role] = await _userManager.GetRolesAsync(user);
		}

		return Ok(claims);
	}

	private static IEnumerable<string> GetDestinations(Claim claim, ClaimsPrincipal principal)
	{
		// Note: by default, claims are NOT automatically included in the access and identity tokens.
		// To allow OpenIddict to serialize them, you must attach them a destination, that specifies
		// whether they should be included in access tokens, in identity tokens or in both.

		switch (claim.Type)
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

			// Never include the security stamp in the access and identity tokens, as it's a secret value.
			case "AspNet.Identity.SecurityStamp": yield break;

			default:
				yield return Destinations.AccessToken;
				yield break;
		}
	}
}