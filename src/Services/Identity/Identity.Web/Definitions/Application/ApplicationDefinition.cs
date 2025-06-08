using Identity.Application.Extensions;

namespace Identity.Web.Definitions.Application;

/// <summary>
/// Application definition - Register MediatR and Domain Services
/// </summary>
public class ApplicationDefinition : Definition
{
	/// <summary>
	/// Configure services
	/// </summary>
	/// <param name="services"></param>
	/// <param name="builder"></param>
	public override void ConfigureServices(IServiceCollection services, WebApplicationBuilder builder)
	{
		// Register Application Services (includes MediatR and Domain Services)
		services.AddApplicationServices();
	}

	public override int Order => 3; // After Infrastructure (Order=2)
}