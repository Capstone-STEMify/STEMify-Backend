using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Infrastructure.Extensions;
using Saga.Orchestrator.Infrastructure.Options;
using Saga.Orchestrator.Infrastructure;
using Saga.Orchestrator.Infrastructure.Repositories;

namespace Saga.Orchestrator.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration
        )
        {
            services.AddControllers();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
            RedisConfig(services, configuration);
            AddInFrastructureServices(services);
            // EF Core DbContext registration (in-memory for now; swap to real DB later)
            services.AddDbContext<SagaDbContext>(options =>
            {
                options.UseInMemoryDatabase("SagaOrchestrator");
            });
            services.AddScoped<ICheckoutSagaRepository, CheckoutSagaRepository>();

            // Bind service endpoints
            services.Configure<ServiceEndpointsOptions>(configuration.GetSection("Services"));

            // Resilient HttpClients (reuse BuildingBlocks/Infrastructure Polly)
            services.AddHttpClient("order", (sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<ServiceEndpointsOptions>>().Value;
                client.BaseAddress = new Uri(options.Order.BaseUrl);
            });
            services.AddHttpClient("product", (sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<ServiceEndpointsOptions>>().Value;
                client.BaseAddress = new Uri(options.Product.BaseUrl);
            });
            services.AddHttpClient("payment", (sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<ServiceEndpointsOptions>>().Value;
                client.BaseAddress = new Uri(options.Payment.BaseUrl);
            });
            return services;
        }

        private static IServiceCollection AddInFrastructureServices(
            this IServiceCollection services
        )
        {
            return services;
        }

        private static IServiceCollection RedisConfig(
            this IServiceCollection services,
            IConfiguration configuration
        )
        {
            var redisConnectionString = configuration.GetConnectionString("Redis");
            if (string.IsNullOrEmpty(redisConnectionString))
            {
                throw new ArgumentNullException("Redis connection string is missing");
            }

            return services;
        }
    }
}
