using Serilog;

namespace Identity.Web.Definitions.Logging;

/// <summary>
/// Logging definition
/// </summary>
public class LoggingDefinition : Definition
{
	/// <summary>
	/// Configure services
	/// </summary>
	/// <param name="services"></param>
	/// <param name="builder"></param>
	public override void ConfigureServices(IServiceCollection services, WebApplicationBuilder builder)
	{
		// Configure Serilog
		builder.Host.UseSerilog((context, configuration) =>
			configuration.ReadFrom.Configuration(context.Configuration));
	}

	/// <summary>
	/// Configure application
	/// </summary>
	/// <param name="app"></param>
	public override void ConfigureApplication(WebApplication app)
	{
		app.UseSerilogRequestLogging();
	}

	public override int Order => -1; // Should be configured first
}