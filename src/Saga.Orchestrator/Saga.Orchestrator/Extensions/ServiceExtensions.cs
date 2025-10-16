using Microsoft.EntityFrameworkCore;
using Saga.Orchestrator.Infrastructure;
using Saga.Orchestrator.Infrastructure.Filters;
using Saga.Orchestrator.Infrastructure.Repositories;
using Saga.Orchestrator.Services;
using Shared.Extensions;
using Shared.Protos.Cart;
using Shared.Protos.Order;
using Shared.Protos.Payment;
using Shared.Protos.Product;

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
            //RedisConfig(services, configuration);
            AddInFrastructureServices(services);
            // EF Core DbContext registration (in-memory for now; swap to real DB later)
            services.AddDbContext<SagaDbContext>(options =>
            {
                options.UseInMemoryDatabase("SagaOrchestrator");
            });

            services.AddScoped<IdempotencyFilter>();
            services.AddScoped<ICheckoutSagaRepository, CheckoutSagaRepository>();
            services.AddScoped<ICheckoutSagaOrchestrator, CheckoutSagaOrchestrator>();

            // Resilient HttpClients (reuse BuildingBlocks/Infrastructure Polly)
            //services.AddHttpClient("order", (sp, client) =>
            //{
            //    var options = sp.GetRequiredService<IOptions<ServiceEndpointsOptions>>().Value;
            //    client.BaseAddress = new Uri(options.Order.BaseUrl);
            //    client.Timeout = TimeSpan.FromSeconds(20);
            //    client.DefaultRequestVersion = HttpVersion.Version20;
            //    client.DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrLower;
            //}).ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            //{
            //    AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
            //    PooledConnectionLifetime = TimeSpan.FromMinutes(5),
            //    EnableMultipleHttp2Connections = true
            //});
            //services.AddHttpClient("product", (sp, client) =>
            //{
            //    var options = sp.GetRequiredService<IOptions<ServiceEndpointsOptions>>().Value;
            //    client.BaseAddress = new Uri(options.Product.BaseUrl);
            //    client.Timeout = TimeSpan.FromSeconds(20);
            //    client.DefaultRequestVersion = HttpVersion.Version20;
            //    client.DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrLower;
            //}).ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            //{
            //    AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
            //    PooledConnectionLifetime = TimeSpan.FromMinutes(5),
            //    EnableMultipleHttp2Connections = true
            //});
            //services.AddHttpClient("payment", (sp, client) =>
            //{
            //    var options = sp.GetRequiredService<IOptions<ServiceEndpointsOptions>>().Value;
            //    client.BaseAddress = new Uri(options.Payment.BaseUrl);
            //    client.Timeout = TimeSpan.FromSeconds(20);
            //    client.DefaultRequestVersion = HttpVersion.Version20;
            //    client.DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrLower;
            //}).ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            //{
            //    AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
            //    PooledConnectionLifetime = TimeSpan.FromMinutes(5),
            //    EnableMultipleHttp2Connections = true
            //});
            //services.AddHttpClient("cart", (sp, client) =>
            //{
            //    var options = sp.GetRequiredService<IOptions<ServiceEndpointsOptions>>().Value;
            //    client.BaseAddress = new Uri(options.Cart.BaseUrl);
            //    client.Timeout = TimeSpan.FromSeconds(10);
            //    client.DefaultRequestVersion = HttpVersion.Version20;
            //    client.DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrLower;
            //}).ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            //{
            //    AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
            //    PooledConnectionLifetime = TimeSpan.FromMinutes(5),
            //    EnableMultipleHttp2Connections = true
            //});

            var grpcCartUrl = GetGrpcUrl(configuration, "GrpcCartUrl", "cart-api");

            services.AddConfiguredGrpcClient<CartService.CartServiceClient>(grpcCartUrl);
            services.AddScoped<IGrpcCartClient, GrpcCartClient>();

            var grpcOrderUrl = GetGrpcUrl(configuration, "GrpcOrderUrl", "order-api");

            services.AddConfiguredGrpcClient<OrderService.OrderServiceClient>(grpcOrderUrl);
            services.AddScoped<IGrpcOrderClient, GrpcOrderClient>();

            var grpcPaymentUrl = GetGrpcUrl(configuration, "GrpcPaymentUrl", "payment-api");

            services.AddConfiguredGrpcClient<PaymentService.PaymentServiceClient>(grpcPaymentUrl);
            services.AddScoped<IGrpcPaymentClient, GrpcPaymentClient>();

            var grpcProductUrl = GetGrpcUrl(configuration, "GrpcProductUrl", "product-api");

            services.AddConfiguredGrpcClient<InventoryService.InventoryServiceClient>(grpcProductUrl);
            services.AddScoped<IGrpcInventoryClient, GrpcInventoryClient>();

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

        private static string GetGrpcUrl(
            IConfiguration config,
            string configKey,
            string serviceName
        )
        {
            // Try to get from configuration first
            var configUrl = config[configKey];

            if (!string.IsNullOrEmpty(configUrl))
            {
                return configUrl;
            }

            // Fallback 1: Try to construct from Azure Container Apps domain
            var containerAppsDomain = Environment.GetEnvironmentVariable(
                "AZURE_CONTAINER_APPS_ENVIRONMENT_DEFAULT_DOMAIN"
            );
            if (!string.IsNullOrEmpty(containerAppsDomain))
            {
                var azureUrl = $"http://{serviceName}.{containerAppsDomain}";
                Console.WriteLine(
                    $"[{configKey}] not found in config. Using Azure fallback: {azureUrl}"
                );
                return azureUrl;
            }

            //  Fallback 2: Development/localhost URLs
            var fallbackUrl = configKey switch
            {
                "GrpcResourceUrl" => "https://localhost:7003",
                "GrpcNotificationUrl" => "https://localhost:7004",
                "GrpcProductUrl" => "https://localhost:7005",
                "GrpcOrderUrl" => "https://localhost:7006",
                "GrpcCartUrl" => "https://localhost:7007",
                "GrpcPaymentUrl" => "https://localhost:7008",
                _ => "http://localhost:8080",
            };

            Console.WriteLine(
                $"[{configKey}] not found. Using development fallback: {fallbackUrl}"
            );
            Console.WriteLine(
                $" Available config keys: {string.Join(", ", config.AsEnumerable().Select(c => c.Key))}"
            );

            return fallbackUrl;
        }
    }
}
