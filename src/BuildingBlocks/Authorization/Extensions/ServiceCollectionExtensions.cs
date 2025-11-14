using BuildingBlocks.Authorization.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Authorization.Extensions;

public static class ServiceCollectionExtensions
{    public static IServiceCollection AddOrganizationPermissions(this IServiceCollection services)
    {
        services.AddMemoryCache();

        services.AddScoped<IPermissionService, PermissionService>();

        return services;
    }
}
