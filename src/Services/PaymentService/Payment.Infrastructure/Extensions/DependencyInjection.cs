using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Payment.Application.Common.Interfaces;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Repositories;

namespace Payment.Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Database
            var connectionString = configuration.GetConnectionString("stemifypayment")
                ?? throw new ArgumentNullException("Connection string 'stemifypayment' not found");

            services.AddDbContext<PaymentDbContext>(options =>
            {
                options.UseNpgsql(connectionString, npgsqlOptions =>
                {
                    npgsqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorCodesToAdd: null
                    );
                });
            });

            // Repositories
            services.AddScoped<IPaymentRepository, PaymentRepository>();

            // Payment Gateways will be registered here
            // services.AddScoped<IPaymentGateway, PayOSGateway>();
            // services.AddScoped<IPaymentGateway, StripeGateway>();

            return services;
        }
    }
}
