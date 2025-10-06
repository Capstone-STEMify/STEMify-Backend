using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Infrastructure.Extensions;
using Saga.Orchestrator.Infrastructure.Options;
using Saga.Orchestrator.Infrastructure.Filters;
using System.Net;
using System.Net.Http;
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
            services.AddScoped<IdempotencyFilter>();

            // Bind service endpoints
            services.Configure<ServiceEndpointsOptions>(configuration.GetSection("Services"));

            // Resilient HttpClients (reuse BuildingBlocks/Infrastructure Polly)
            services.AddHttpClient("order", (sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<ServiceEndpointsOptions>>().Value;
                client.BaseAddress = new Uri(options.Order.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(20);
                client.DefaultRequestVersion = HttpVersion.Version20;
                client.DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrLower;
            }).ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                PooledConnectionLifetime = TimeSpan.FromMinutes(5),
                EnableMultipleHttp2Connections = true
            });
            services.AddHttpClient("product", (sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<ServiceEndpointsOptions>>().Value;
                client.BaseAddress = new Uri(options.Product.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(20);
                client.DefaultRequestVersion = HttpVersion.Version20;
                client.DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrLower;
            }).ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                PooledConnectionLifetime = TimeSpan.FromMinutes(5),
                EnableMultipleHttp2Connections = true
            });
            services.AddHttpClient("payment", (sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<ServiceEndpointsOptions>>().Value;
                client.BaseAddress = new Uri(options.Payment.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(20);
                client.DefaultRequestVersion = HttpVersion.Version20;
                client.DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrLower;
            }).ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                PooledConnectionLifetime = TimeSpan.FromMinutes(5),
                EnableMultipleHttp2Connections = true
            });
            services.AddHttpClient("cart", (sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<ServiceEndpointsOptions>>().Value;
                client.BaseAddress = new Uri(options.Cart.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(10);
                client.DefaultRequestVersion = HttpVersion.Version20;
                client.DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrLower;
            }).ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                PooledConnectionLifetime = TimeSpan.FromMinutes(5),
                EnableMultipleHttp2Connections = true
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
