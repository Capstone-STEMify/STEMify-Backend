using Identity.Infrastructor.Identity;
using Identity.Infrastructor.Persistence;
using Microsoft.AspNetCore.Identity;
using OpenIddict.Abstractions;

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
			options.Password.RequiredLength = 6;
			options.Password.RequireDigit = true;
			options.Password.RequireLowercase = true;
			options.Password.RequireUppercase = true;
			options.Password.RequireNonAlphanumeric = false;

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
				// Set the authorization endpoint
				options.SetAuthorizationEndpointUris("/connect/authorize")
					.SetTokenEndpointUris("/connect/token")
					.SetUserInfoEndpointUris("/connect/userinfo")
					.SetEndSessionEndpointUris("/connect/logout")
					.SetIntrospectionEndpointUris("/connect/introspect");

				// Enable authorization code flow
				options.AllowAuthorizationCodeFlow()
					.AllowClientCredentialsFlow()
					.AllowRefreshTokenFlow()
					.AllowPasswordFlow(); // 🔥 Enable Resource Owner Password Flow for Next.js

				// Enable PKCE
				options.RequireProofKeyForCodeExchange();

				// Development certificates (replace with production certificates)
				options.AddDevelopmentEncryptionCertificate()
					.AddDevelopmentSigningCertificate();

				// ASP.NET Core integration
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

	public override int Order => 2;
}