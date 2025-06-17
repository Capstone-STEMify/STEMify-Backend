using System.Reflection;
using Common.Logging;
using FluentValidation;
using Identity.Application.Common.Behaviours;
using Identity.Domain.Services;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Identity.Application.Extensions;

/// <summary>
/// Dependency injection configuration for Application layer
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Add application services following Clean Architecture pattern
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register MediatR
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
        });

        // Register MediatR Behaviors (Order matters!)
        // Use Common.Logging LoggingBehavior instead of local implementation
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddTransient(typeof(IStreamPipelineBehavior<,>), typeof(StreamLoggingBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(PerformanceBehaviour<,>));

        // Register FluentValidation
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Register Domain Services
        services.AddScoped<IUserDomainService, UserDomainService>();

        return services;
    }
}
