using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using Identity.Domain.Services;

namespace Identity.Application.Extensions;

public static class DependencyInjection
{
	public static IServiceCollection AddApplicationServices(this IServiceCollection services)
	{
		services.AddMediatR(cfg =>
		{
			cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
		});

		// Register Domain Services
		services.AddScoped<IUserDomainService, UserDomainService>();

		return services;
	}
}