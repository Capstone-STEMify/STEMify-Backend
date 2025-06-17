using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProxyService.Proxy.AgeRangeGrpcProxy;
using ProxyService.Proxy.CategoryGrpcProxy;
using ProxyService.Proxy.CourseGrpcProxy;
using ProxyService.Proxy.SkillGrpcProxy;
using ProxyService.Proxy.StandardGrpcProxy;
using Shared.Protos.Resource;
using Shared.Protos.Classroom;
using ProxyService.Proxy.ClassroomProxy;
using ProxyService.Proxy.ClassroomGrpcProxy;
using Grpc.Net.Client.Configuration;
using Shared.Extensions;
using ProxyService.Proxy.EnrollmentGrpcProxy;
using Shared.Protos.Enrollment;

namespace ProxyService.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddGrpcClients(this IServiceCollection services,
            IConfiguration config)
        {
            // Add Grpc client factory
            services.AddConfiguredGrpcClient<CourseService.CourseServiceClient>(config["GrpcResourceUrl"]);
            services.AddConfiguredGrpcClient<AgeRangeService.AgeRangeServiceClient>(config["GrpcResourceUrl"]);
            services.AddConfiguredGrpcClient<CategoryService.CategoryServiceClient>(config["GrpcResourceUrl"]);
            services.AddConfiguredGrpcClient<SkillService.SkillServiceClient>(config["GrpcResourceUrl"]);
            services.AddConfiguredGrpcClient<StandardService.StandardServiceClient>(config["GrpcResourceUrl"]);
            services.AddConfiguredGrpcClient<GrpcClassroom.GrpcClassroomClient>(config["GrpcClassroomUrl"]);
            services.AddConfiguredGrpcClient<GrpcEnrollment.GrpcEnrollmentClient>(config["GrpcClassroomUrl"]);

            services.AddScoped<ICourseServiceProxy, CourseServiceProxy>();
            services.AddScoped<IAgeRangeServiceProxy, AgeRangeServiceProxy>();
            services.AddScoped<ICategoryServiceProxy, CategoryServiceProxy>();
            services.AddScoped<ISkillServiceProxy, SkillServiceProxy>();
            services.AddScoped<IStandardServiceProxy, StandardServiceProxy>();
            services.AddScoped<IClassroomServiceProxy, ClassroomServiceProxy>();
            services.AddScoped<IEnrollmentServiceProxy, EnrollmentServiceProxy>();

            return services;
        }
    }
}
