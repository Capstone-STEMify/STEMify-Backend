using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProxyService.Proxy.AgeRangeGrpcProxy;
using ProxyService.Proxy.AnswerGrpcProxy;
using ProxyService.Proxy.CategoryGrpcProxy;
using ProxyService.Proxy.ClassroomGrpcProxy;
using ProxyService.Proxy.ClassroomProxy;
using ProxyService.Proxy.ClassroomResourceProxy;
using ProxyService.Proxy.ContentGrpcProxy;
using ProxyService.Proxy.CourseGrpcProxy;
using ProxyService.Proxy.EnrollmentGrpcProxy;
using ProxyService.Proxy.LessonGrpcProxy;
using ProxyService.Proxy.NotificationGrpcProxy;
using ProxyService.Proxy.QuestionGrpcProxy;
using ProxyService.Proxy.QuizGrpcProxy;
using ProxyService.Proxy.SectionGrpcProxy;
using ProxyService.Proxy.SkillGrpcProxy;
using ProxyService.Proxy.StandardGrpcProxy;
using ProxyService.Proxy.StudentProgressProxy;
using Shared.Extensions;
using Shared.Protos.Classroom;
using Shared.Protos.Enrollment;
using Shared.Protos.Notification;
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
            var grpcResourceUrl = GetGrpcUrl(config, "GrpcResourceUrl", "resource-api");
            var grpcClassroomUrl = GetGrpcUrl(config, "GrpcClassroomUrl", "classroom-api");
            var grpcNotificationUrl = GetGrpcUrl(config, "GrpcNotificationUrl", "notification-api");

            services.AddConfiguredGrpcClient<CourseService.CourseServiceClient>(grpcResourceUrl);
            services.AddConfiguredGrpcClient<AgeRangeService.AgeRangeServiceClient>(
                grpcResourceUrl
            );
            services.AddConfiguredGrpcClient<CategoryService.CategoryServiceClient>(
                grpcResourceUrl
            );
            services.AddConfiguredGrpcClient<SkillService.SkillServiceClient>(grpcResourceUrl);
            services.AddConfiguredGrpcClient<StandardService.StandardServiceClient>(
                grpcResourceUrl
            );
            services.AddConfiguredGrpcClient<LessonService.LessonServiceClient>(grpcResourceUrl);
            services.AddConfiguredGrpcClient<SectionService.SectionServiceClient>(grpcResourceUrl);
            services.AddConfiguredGrpcClient<ContentService.ContentServiceClient>(grpcResourceUrl);
            services.AddConfiguredGrpcClient<QuizService.QuizServiceClient>(grpcResourceUrl);
            services.AddConfiguredGrpcClient<QuestionService.QuestionServiceClient>(
                grpcResourceUrl
            );
            services.AddConfiguredGrpcClient<AnswerService.AnswerServiceClient>(grpcResourceUrl);

            // ✅ Classroom service gRPC clients
            services.AddConfiguredGrpcClient<GrpcClassroom.GrpcClassroomClient>(grpcClassroomUrl);
            services.AddConfiguredGrpcClient<GrpcEnrollment.GrpcEnrollmentClient>(grpcClassroomUrl);
            services.AddConfiguredGrpcClient<GrpcStudentProgress.GrpcStudentProgressClient>(
                grpcClassroomUrl
            );
            services.AddConfiguredGrpcClient<GrpcClassroomResource.GrpcClassroomResourceClient>(
                grpcClassroomUrl
            );

            // ✅ Notification service gRPC clients
            services.AddConfiguredGrpcClient<NotificationService.NotificationServiceClient>(
                grpcNotificationUrl
            );

            // Register proxy services
            services.AddScoped<ICourseServiceProxy, CourseServiceProxy>();
            services.AddScoped<IAgeRangeServiceProxy, AgeRangeServiceProxy>();
            services.AddScoped<ICategoryServiceProxy, CategoryServiceProxy>();
            services.AddScoped<ISkillServiceProxy, SkillServiceProxy>();
            services.AddScoped<IStandardServiceProxy, StandardServiceProxy>();
            services.AddScoped<ILessonServiceProxy, LessonServiceProxy>();
            services.AddScoped<ISectionServiceProxy, SectionServiceProxy>();
            services.AddScoped<IContentServiceProxy, ContentServiceProxy>();
            services.AddScoped<IQuizServiceProxy, QuizServiceProxy>();
            services.AddScoped<IQuestionServiceProxy, QuestionServiceProxy>();
            services.AddScoped<IAnswerServiceProxy, AnswerServiceProxy>();
            services.AddScoped<IClassroomServiceProxy, ClassroomServiceProxy>();
            services.AddScoped<IClassroomResourceServiceProxy, ClassroomResourceServiceProxy>();
            services.AddScoped<IEnrollmentServiceProxy, EnrollmentServiceProxy>();
            services.AddScoped<INotificationServiceProxy, NotificationServiceProxy>();
            services.AddScoped<IStudentProgressServiceProxy, StudentProgressServiceProxy>();

            return services;
        }

        /// <summary>
        /// 🧪 TESTING: Only register Classroom-related gRPC clients
        /// Use this method during development when testing only Classroom functionality
        /// </summary>
        public static IServiceCollection AddClassroomGrpcClients(
            this IServiceCollection services,
            IConfiguration config
        )
        {
            var grpcClassroomUrl = GetGrpcUrl(config, "GrpcClassroomUrl", "classroom-api");

            // ✅ Only Classroom service gRPC clients
            services.AddConfiguredGrpcClient<GrpcClassroom.GrpcClassroomClient>(grpcClassroomUrl);
            services.AddConfiguredGrpcClient<GrpcEnrollment.GrpcEnrollmentClient>(grpcClassroomUrl);
            services.AddConfiguredGrpcClient<GrpcStudentProgress.GrpcStudentProgressClient>(
                grpcClassroomUrl
            );
            services.AddConfiguredGrpcClient<GrpcClassroomResource.GrpcClassroomResourceClient>(
                grpcClassroomUrl
            );

            // ✅ Register only Classroom-related proxy services
            services.AddScoped<IClassroomServiceProxy, ClassroomServiceProxy>();
            services.AddScoped<IClassroomResourceServiceProxy, ClassroomResourceServiceProxy>();
            services.AddScoped<IEnrollmentServiceProxy, EnrollmentServiceProxy>();
            services.AddScoped<IStudentProgressServiceProxy, StudentProgressServiceProxy>();

            return services;
        }

        /// <summary>
        /// Get gRPC URL with validation and fallback logic
        /// </summary>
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
                // ✅ Azure Container Apps gRPC URLs - try with port first, fallback to no port
                var azureUrlWithPort = configKey switch
                {
                    "GrpcClassroomUrl" => $"http://{serviceName}.{containerAppsDomain}:8080",
                    "GrpcResourceUrl" => $"http://{serviceName}.{containerAppsDomain}:8080",
                    "GrpcNotificationUrl" => $"http://{serviceName}.{containerAppsDomain}:8080",
                    "GrpcIdentityUrl" => $"http://identity-api.{containerAppsDomain}:8080",
                    _ => $"http://{serviceName}.{containerAppsDomain}:8080",
                };

                // Alternative without port for Azure Container Apps internal communication
                var azureUrlNoPort = configKey switch
                {
                    "GrpcClassroomUrl" => $"http://{serviceName}.{containerAppsDomain}",
                    "GrpcResourceUrl" => $"http://{serviceName}.{containerAppsDomain}",
                    "GrpcNotificationUrl" => $"http://{serviceName}.{containerAppsDomain}",
                    "GrpcIdentityUrl" => $"http://identity-api.{containerAppsDomain}",
                    _ => $"http://{serviceName}.{containerAppsDomain}",
                };

                Console.WriteLine(
                    $"⚠️ [{configKey}] not found in config. Using Azure fallback with port: {azureUrlWithPort}"
                );
                Console.WriteLine(
                    $"ℹ️ Alternative without port available: {azureUrlNoPort}"
                );
                return azureUrlWithPort;
            }

            // Fallback 2: Development/localhost URLs
            var fallbackUrl = configKey switch
            {
                "GrpcNotificationUrl" => "http://localhost:7004",
                "GrpcResourceUrl" => "https://localhost:7003",
                "GrpcClassroomUrl" => "https://localhost:7001",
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
