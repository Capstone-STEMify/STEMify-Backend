using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProxyService.Proxy.CourseGrpcProxy;
using Shared.Protos.Resource;

namespace ProxyService.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddGrpcClients(this IServiceCollection services,
            IConfiguration config)
        {
            services.AddGrpcClient<CourseService.CourseServiceClient>(o =>
            {
                o.Address = new Uri(config["AppSettings:ResourceUrl"]);
            });

            services.AddScoped<ICourseServiceProxy, CourseServiceProxy>();

            return services;
        }
    }
}
