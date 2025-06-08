using Identity.Application.Extensions;

namespace Identity.Web.Definitions;

/// <summary>
/// Application definition
/// </summary>
public abstract class Definition
{
	/// <summary>
	/// Configure services
	/// </summary>
	/// <param name="services"></param>
	/// <param name="builder"></param>
	public virtual void ConfigureServices(IServiceCollection services, WebApplicationBuilder builder)
	{
		// services for DI
	}

	/// <summary>
	/// Configure application
	/// </summary>
	/// <param name="app"></param>
	public virtual void ConfigureApplication(WebApplication app)
	{
		// pipeline configuration
	}

	/// <summary>
	/// Gets definition order
	/// </summary>
	public virtual int Order => 0;
}