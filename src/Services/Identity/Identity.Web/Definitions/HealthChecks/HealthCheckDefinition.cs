using Identity.Infrastructor.Persistence;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Identity.Web.Definitions.HealthChecks;

/// <summary>
/// Health check definition
/// </summary>
public class HealthCheckDefinition : Definition
{
	/// <summary>
	/// Configure services
	/// </summary>
	/// <param name="services"></param>
	/// <param name="builder"></param>
	public override void ConfigureServices(IServiceCollection services, WebApplicationBuilder builder)
	{
		services.AddHealthChecks()
			.AddDbContextCheck<ApplicationDbContext>("database")
			.AddCheck("identity-server", () => HealthCheckResult.Healthy("Identity Server is running"), ["ready"]);
	}

	public override int Order => 99;
}