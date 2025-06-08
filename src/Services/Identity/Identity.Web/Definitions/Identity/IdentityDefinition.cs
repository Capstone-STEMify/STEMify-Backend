using Identity.Infrastructor.Identity;
using Identity.Infrastructor.Persistence;
using Identity.Web.Services;
using Identity.Application.Common.Interfaces;
using Microsoft.AspNetCore.Identity;
using OpenIddict.Validation.AspNetCore;

namespace Identity.Web.Definitions.Identity;

/// <summary>
/// Identity definition - Only Web-specific Identity services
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
		// Register Web-specific services only (Infrastructure already handles Identity & OpenIddict)
		services.AddScoped<IOpenIddictConfigurationService, OpenIddictConfigurationService>();
		services.AddScoped<IDatabaseHealthService, DatabaseHealthService>();
		services.AddScoped<IOpenIddictApplicationService, OpenIddictApplicationService>();
		services.AddHttpContextAccessor();

		// Configure authentication (only if not already configured)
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

	public override int Order => 100; // After Infrastructure (Order=2)
}