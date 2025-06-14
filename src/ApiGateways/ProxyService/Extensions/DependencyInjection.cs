using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProxyService.Proxy.AgeRangeGrpcProxy;
using ProxyService.Proxy.CategoryGrpcProxy;
using ProxyService.Proxy.CourseGrpcProxy;
using ProxyService.Proxy.SkillGrpcProxy;
using ProxyService.Proxy.StandardGrpcProxy;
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
            services.AddGrpcClient<AgeRangeService.AgeRangeServiceClient>(o =>
            {
                o.Address = new Uri(config["AppSettings:ResourceUrl"]);
            });
            services.AddGrpcClient<CategoryService.CategoryServiceClient>(o =>
            {
                o.Address = new Uri(config["AppSettings:ResourceUrl"]);
            });
            services.AddGrpcClient<SkillService.SkillServiceClient>(o =>
            {
                o.Address = new Uri(config["AppSettings:ResourceUrl"]);
            });
            services.AddGrpcClient<StandardService.StandardServiceClient>(o =>
            {
                o.Address = new Uri(config["AppSettings:ResourceUrl"]);
            });

            services.AddScoped<ICourseServiceProxy, CourseServiceProxy>();
            services.AddScoped<IAgeRangeServiceProxy, AgeRangeServiceProxy>();
            services.AddScoped<ICategoryServiceProxy, CategoryServiceProxy>();
            services.AddScoped<ISkillServiceProxy, SkillServiceProxy>();
            services.AddScoped<IStandardServiceProxy, StandardServiceProxy>();

            return services;
        }
    }
}
