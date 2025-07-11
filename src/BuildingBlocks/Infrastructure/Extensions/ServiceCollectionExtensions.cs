using Infrastructure.HealthChecks;
using Infrastructure.Idempotency;
using Infrastructure.Resilience;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPollyResilience(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.Configure<PollyResilienceOptions>(configuration.GetSection("PollyResilience"));

        services.AddSingleton<IPollyResilienceService, PollyResilienceService>();

        return services;
    }

    public static IServiceCollection AddCustomHealthChecks(this IServiceCollection services)
    {
        services.AddHealthChecks();

        return services;
    }

    public static IServiceCollection AddDatabaseHealthCheck<TDbContext>(
        this IServiceCollection services
    )
        where TDbContext : DbContext
    {
        services.AddScoped<IHealthCheckService, DatabaseHealthCheck<TDbContext>>();

        return services;
    }

    public static IServiceCollection AddIdempotency(this IServiceCollection services)
    {
        // Dang dùng InMemory implementation
        // Trong production có thể thay bằng Redis-based implementation
        services.AddSingleton<IIdempotencyService, InMemoryIdempotencyService>();

        return services;
    }

    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddPollyResilience(configuration);
        services.AddCustomHealthChecks();
        services.AddIdempotency();

        return services;
    }
}
