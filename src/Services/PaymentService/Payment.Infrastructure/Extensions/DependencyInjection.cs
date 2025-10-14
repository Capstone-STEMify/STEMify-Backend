using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Payment.Application.Common.Interfaces;
using Payment.Application.Common.Interfaces.Grpc;
using Payment.Application.Common.Interfaces.Stripe;
using Payment.Infrastructure.Events;
using Payment.Infrastructure.Gateways;
using Payment.Infrastructure.Gateways.Settings;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Repositories;
using Payment.Infrastructure.Services.Grpc;
using Shared.Extensions;
using Shared.Protos.Order;
using Shared.Protos.Product;
using Sieve.Services;

namespace Payment.Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Note: DbContext is registered in Program.cs using Aspire's AddNpgsqlDbContext
            // No need to register it here

            // Repositories
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<IPaymentUnitOfWork, PaymentUnitOfWork>();

            services.AddScoped<IWebhookService, StripeWebhookService>();

            services.AddScoped<ISieveProcessor, SieveProcessor>();
            // Event Publishers
            services.AddScoped<IPaymentEventPublisher, PaymentEventPublisher>();

            // Payment Gateway Settings
            services.Configure<PayOSSettings>(configuration.GetSection("PaymentGateways:PayOS"));

            // Payment Gateways
            services.AddScoped<IPaymentGateway, PayOSGateway>();
            services.AddScoped<IPaymentGateway, StripeGateway>();
            services.AddScoped<IPaymentGatewayFactory, PaymentGatewayFactory>();

            var grpcProductUrl = GetGrpcUrl(configuration, "GrpcProductUrl", "product-api");
            services.AddConfiguredGrpcClient<InventoryService.InventoryServiceClient>(grpcProductUrl);
            services.AddScoped<IGrpcReservationClient, GrpcReservationClient>();

            var grpcOrderUrl = GetGrpcUrl(configuration, "GrpcOrderUrl", "order-api");
            services.AddConfiguredGrpcClient<OrderService.OrderServiceClient>(grpcOrderUrl);
            services.AddScoped<IGrpcOrderClient, GrpcOrderClient>();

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

            // ✅ Fallback 1: Try to construct from Azure Container Apps domain
            var containerAppsDomain = Environment.GetEnvironmentVariable(
                "AZURE_CONTAINER_APPS_ENVIRONMENT_DEFAULT_DOMAIN"
            );
            if (!string.IsNullOrEmpty(containerAppsDomain))
            {
                var azureUrl = $"http://{serviceName}.{containerAppsDomain}";
                Console.WriteLine(
                    $"⚠️ [{configKey}] not found in config. Using Azure fallback: {azureUrl}"
                );
                return azureUrl;
            }

            // ✅ Fallback 2: Development/localhost URLs
            var fallbackUrl = configKey switch
            {
                "GrpcResourceUrl" => "https://localhost:7003",
                "GrpcIdentityUrl" => "https://localhost:7002",
                "GrpcProductUrl" => "https://localhost:7005",
                "GrpcOrderUrl" => "https://localhost:7006",
                _ => "http://localhost:8080",
            };

            Console.WriteLine(
                $"❌ [{configKey}] not found. Using development fallback: {fallbackUrl}"
            );
            Console.WriteLine(
                $"🔍 Available config keys: {string.Join(", ", config.AsEnumerable().Select(c => c.Key))}"
            );

            return fallbackUrl;
        }
    }
}
