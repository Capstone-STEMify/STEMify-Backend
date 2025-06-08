using Identity.Infrastructor.Extensions;
using Identity.Infrastructor.Persistence;
using Infrastructure.Common;
using Contracts.Common.Interfaces;

namespace Identity.Web.Definitions.Infrastructure;

/// <summary>
/// Infrastructure definition - Register repositories, Unit of Work, and infrastructure services
/// </summary>
public class InfrastructureDefinition : Definition
{
	/// <summary>
	/// Configure services
	/// </summary>
	/// <param name="services"></param>
	/// <param name="builder"></param>
	public override void ConfigureServices(IServiceCollection services, WebApplicationBuilder builder)
	{
		// Get connection string using same logic as DatabaseDefinition
		string connectionString;

		var aspireConnectionString = builder.Configuration.GetConnectionString("STEMifyIdentity");

		if (!string.IsNullOrEmpty(aspireConnectionString))
		{
			connectionString = aspireConnectionString;
		}
		else
		{
			connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
				?? Environment.GetEnvironmentVariable("POSTGRES_CONNECTION_STRING")
				?? throw new InvalidOperationException(
					"No database connection string found. Please configure 'DefaultConnection' in appsettings.json or set POSTGRES_CONNECTION_STRING environment variable.");
		}

		// Register base UnitOfWork (required by repositories)
		services.AddScoped<IUnitOfWork<ApplicationDbContext>, UnitOfWork<ApplicationDbContext>>();

		// Register Infrastructure Services (repositories, Unit of Work, domain services)
		services.AddInfrastructureServices(connectionString);
	}

	public override int Order => 2; // After Database (Order=1)
}