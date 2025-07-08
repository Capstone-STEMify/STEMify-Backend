using System.Reflection;
using FluentValidation;
using Infrastructure.Idempotency;
using Infrastructure.Resilience;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Notification.Application.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services,
            IConfiguration configuration
        )
        {
            services.AddMediatR(config =>
                config.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly())
            );

            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            services.AddScoped<IIdempotencyService, InMemoryIdempotencyService>();
            services.AddScoped<IPollyResilienceService, PollyResilienceService>();

            services.AddGrpc();

            return services;
        }
    }
}
