using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Payment.Application.Common.Interfaces;
using Payment.Infrastructure.Repositories;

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

            // Payment Gateways will be registered here
            // services.AddScoped<IPaymentGateway, PayOSGateway>();
            // services.AddScoped<IPaymentGateway, StripeGateway>();

            return services;
        }
    }
}
