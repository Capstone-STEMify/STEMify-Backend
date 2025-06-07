using Identity.Infrastructor.Identity;
using Identity.Infrastructor.Persistence;
using Identity.Web.Services;
using Identity.Application.Common.Interfaces;
using Microsoft.AspNetCore.Identity;
using OpenIddict.Validation.AspNetCore;

namespace Identity.Web.Definitions.Identity;

/// <summary>
/// Identity definition
/// </summary>
public class IdentityDefinition : Definition
{
	/// <summary>
	/// Configure services
	/// </summary>
	/// <param name="services"></param>
	/// <param name="builder"></param>
	public override void ConfigureServices(IServiceCollection services, WebApplicationBuilder builder)
	{
		// Configure ASP.NET Core Identity
		services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
		{
			// Password settings
			options.Password.RequireDigit = true;
			options.Password.RequireLowercase = true;
			options.Password.RequireNonAlphanumeric = true;
			options.Password.RequireUppercase = true;
			options.Password.RequiredLength = 8;

			options.User.RequireUniqueEmail = true;
			options.SignIn.RequireConfirmedEmail = false;
		})
		.AddEntityFrameworkStores<ApplicationDbContext>()
		.AddDefaultTokenProviders();

		// Configure OpenIddict
		services.AddOpenIddict()
			.AddCore(options =>
			{
				options.UseEntityFrameworkCore()
					.UseDbContext<ApplicationDbContext>()
					.ReplaceDefaultEntities<Guid>();
			})
			.AddServer(options =>
			{
				// Set authorization and token endpoints
				options.SetAuthorizationEndpointUris("/connect/authorize")
					.SetTokenEndpointUris("/connect/token")
					.SetUserInfoEndpointUris("/connect/userinfo")
					.SetEndSessionEndpointUris("/connect/logout")
					.SetIntrospectionEndpointUris("/connect/introspect");

				// Enable the authorization code flow
				options.AllowAuthorizationCodeFlow()
					.AllowClientCredentialsFlow()
					.AllowPasswordFlow()
					.AllowRefreshTokenFlow();

				// Enable PKCE
				options.RequireProofKeyForCodeExchange();

				// Development certificates (replace with production certificates)
				options.AddDevelopmentEncryptionCertificate()
					.AddDevelopmentSigningCertificate();

				// Register ASP.NET Core host
				options.UseAspNetCore()
					.EnableAuthorizationEndpointPassthrough()
					.EnableTokenEndpointPassthrough()
					.EnableUserInfoEndpointPassthrough()
					.EnableEndSessionEndpointPassthrough();

				// Disable access token encryption for simplicity
				options.DisableAccessTokenEncryption();
			})
			.AddValidation(options =>
			{
				options.UseLocalServer();
				options.UseAspNetCore();
			});

		// Register custom services
		services.AddScoped<IOpenIddictConfigurationService, OpenIddictConfigurationService>();
		services.AddScoped<IDatabaseHealthService, DatabaseHealthService>();
		services.AddScoped<IOpenIddictApplicationService, OpenIddictApplicationService>();
		services.AddHttpContextAccessor();

		// Configure authentication
		services.AddAuthentication()
			.AddCookie(options =>
			{
				options.LoginPath = "/Account/Login";
				options.LogoutPath = "/Account/Logout";
			});

		services.AddAuthorization();
	}

	/// <summary>
	/// Configure application
	/// </summary>
	/// <param name="app"></param>
	public override void ConfigureApplication(WebApplication app)
	{
		app.UseAuthentication();
		app.UseAuthorization();
	}

	public override int Order => 100;
}