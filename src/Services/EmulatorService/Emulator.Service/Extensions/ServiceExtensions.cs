using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Emulator.Service.Interfaces;
using Emulator.Service.Services;
using Emulator.Repository.Interfaces;
using Emulator.Repository.Implementations;
using Emulator.Repository.Configuration;
using MongoDB.Driver;
using Microsoft.Extensions.Options;

namespace Emulator.Service.Extensions;

/// <summary>
/// Dependency injection extensions for Service layer
/// </summary>
public static class ServiceExtensions
{
    public static IServiceCollection AddServiceServices(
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

        // Repository registrations
        services.AddScoped<IEmulationRepository, EmulationRepository>();
        services.AddScoped<ITemplateRepository, TemplateRepository>(); 

        // Service registrations
        services.AddScoped<IValidationService, ValidationService>();
        services.AddScoped<IEmulationService, EmulationService>();
        services.AddScoped<ITemplateService, TemplateService>();

        return services;
    }
}
