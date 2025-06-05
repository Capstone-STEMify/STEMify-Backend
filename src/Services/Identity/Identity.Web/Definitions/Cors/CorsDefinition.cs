namespace Identity.Web.Definitions.Cors;

/// <summary>
/// CORS definition
/// </summary>
public class CorsDefinition : Definition
{
	public const string PolicyName = "DefaultCorsPolicy";

	/// <summary>
	/// Configure services
	/// </summary>
	/// <param name="services"></param>
	/// <param name="builder"></param>
	public override void ConfigureServices(IServiceCollection services, WebApplicationBuilder builder)
	{
		var origins = builder.Configuration["Cors:Origins"]?.Split(';') ?? Array.Empty<string>();

		services.AddCors(options =>
		{
			options.AddPolicy(PolicyName, policy =>
			{
				if (builder.Environment.IsDevelopment())
				{
					policy.AllowAnyOrigin()
						.AllowAnyMethod()
						.AllowAnyHeader();
				}
				else
				{
					policy.WithOrigins(origins)
						.AllowAnyMethod()
						.AllowAnyHeader()
						.AllowCredentials();
				}
			});
		});
	}

	/// <summary>
	/// Configure application
	/// </summary>
	/// <param name="app"></param>
	public override void ConfigureApplication(WebApplication app)
	{
		app.UseCors(PolicyName);
	}

	public override int Order => 0;
}