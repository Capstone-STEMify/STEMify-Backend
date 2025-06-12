using Contracts.Abstractions.Persistence;
using Contracts.Abstractions.Services;
using Infrastructure.Abstractions.Services.File;
using Infrastructure.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Resource.Infrastructure.Persistence;

namespace Resource.Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration config)
        {
            // Registers the database context with the DI container
            services.AddDbContext<ResourceDbContext>(opt =>
            {
                opt.UseNpgsql(config.GetConnectionString("DefaultConnection"));
            });

            services.AddScoped<IFileReader, FileReader>();
            services.AddScoped<ResourceDbContextSeed>();
            services.AddScoped(typeof(IUnitOfWork<>), typeof(UnitOfWork<>));
            services.AddScoped(typeof(IRepositoryBaseAsync<,,>), typeof(RepositoryBaseAsync<,,>));

            return services;
        }
    }
}
