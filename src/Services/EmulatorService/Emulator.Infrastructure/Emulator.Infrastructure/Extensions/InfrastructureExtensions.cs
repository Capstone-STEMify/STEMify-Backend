using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using Emulator.Core.Interfaces;
using Emulator.Infrastructure.Configuration;
using Emulator.Infrastructure.Repositories;
using Emulator.Infrastructure.Services;
using Microsoft.Extensions.Options;

namespace Emulator.Infrastructure.Extensions;

/// <summary>
/// Dependency injection extensions for Infrastructure layer
/// </summary>
public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // MongoDB Configuration
        services.Configure<MongoDbSettings>(options =>
            configuration.GetSection("MongoDb").Bind(options));

        services.AddSingleton<IMongoClient>(sp =>
        {
            var mongoSettings = new MongoDbSettings();
            configuration.GetSection("MongoDb").Bind(mongoSettings);
            return new MongoClient(mongoSettings.ConnectionString);
        });

        // Redis Configuration (optional for now)
        services.Configure<RedisSettings>(options =>
            configuration.GetSection("Redis").Bind(options));

        // Repository registrations
        services.AddScoped<IEmulationRepository, EmulationRepository>();

        // Service registrations
        services.AddScoped<IValidationService, ValidationService>();
        services.AddScoped<IEmulationService, EmulationService>();

        return services;
    }
}
