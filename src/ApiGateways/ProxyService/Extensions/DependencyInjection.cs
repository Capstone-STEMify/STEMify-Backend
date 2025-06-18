using Grpc.Net.Client.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProxyService.Proxy.AgeRangeGrpcProxy;
using ProxyService.Proxy.CategoryGrpcProxy;
using ProxyService.Proxy.ClassroomGrpcProxy;
using ProxyService.Proxy.ClassroomProxy;
using ProxyService.Proxy.CourseGrpcProxy;
using ProxyService.Proxy.EnrollmentGrpcProxy;
using ProxyService.Proxy.SkillGrpcProxy;
using ProxyService.Proxy.StandardGrpcProxy;
using Shared.Extensions;
using Shared.Protos.Classroom;
using Shared.Protos.Enrollment;
using Shared.Protos.Resource;

namespace ProxyService.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddGrpcClients(
            this IServiceCollection services,
            IConfiguration config
        )
        {
            // Add Grpc client factory
            services.AddConfiguredGrpcClient<CourseService.CourseServiceClient>(
                config["GrpcResourceUrl"]
            );
            services.AddConfiguredGrpcClient<AgeRangeService.AgeRangeServiceClient>(
                config["GrpcResourceUrl"]
            );
            services.AddConfiguredGrpcClient<CategoryService.CategoryServiceClient>(
                config["GrpcResourceUrl"]
            );
            services.AddConfiguredGrpcClient<SkillService.SkillServiceClient>(
                config["GrpcResourceUrl"]
            );
            services.AddConfiguredGrpcClient<StandardService.StandardServiceClient>(
                config["GrpcResourceUrl"]
            );
            services.AddConfiguredGrpcClient<GrpcClassroom.GrpcClassroomClient>(
                config["GrpcClassroomUrl"]
            );
            services.AddConfiguredGrpcClient<GrpcEnrollment.GrpcEnrollmentClient>(
                config["GrpcClassroomUrl"]
            );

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
