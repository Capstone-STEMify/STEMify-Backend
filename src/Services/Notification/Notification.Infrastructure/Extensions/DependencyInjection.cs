using Contracts.Abstractions.Services;
using Infrastructure.Abstractions.Services.File;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Notification.Application.Common.Interfaces;
using Notification.Application.Common.Interfaces.Repositories;
using Notification.Infrastructure.Data;
using Notification.Infrastructure.Persistence;
using Notification.Infrastructure.Persistence.Repositories;
using Sieve.Services;

namespace Notification.Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            IConfiguration config
        )
        {
            // services.AddDbContext<NotificationDbContext>(opt =>
            // {
            //     opt.UseNpgsql(config.GetConnectionString("stemifynotification"));
            // });
            services.AddScoped<ISieveProcessor, SieveProcessor>();

            services.AddScoped<INotificationUnitOfWork, NotificationUnitOfWork>();

            services.AddScoped<IFileReader, FileReader>();
            services.AddScoped<NotificationDbContextSeed>();

            services.AddScoped<INotificationRepository, NotificationRepository>();
            services.AddScoped<IDeviceRepository, DeviceRepository>();

            return services;
        }
    }
}
