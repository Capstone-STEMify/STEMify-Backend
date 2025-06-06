using Business.BusinessServices.CourseBusiness;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Business.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddScoped<ICourseBusiness, CourseBusiness>();

            return services;
        }
    }
}
