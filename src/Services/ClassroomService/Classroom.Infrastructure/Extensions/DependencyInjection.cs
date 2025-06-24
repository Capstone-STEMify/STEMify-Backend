using Caching.Cache;
using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Common.Interfaces.Grpc;
using Classroom.Application.Common.Interfaces.Repositories;
using Classroom.Infrastructure.Persistence;
using Classroom.Infrastructure.Persistence.Repositories;
using Classroom.Infrastructure.Services.Cache;
using Classroom.Infrastructure.Services.Grpc;
using Contracts.Abstractions.Services;
using Infrastructure.Abstractions.Services.File;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Protos.Resource;
using Sieve.Services;

namespace Classroom.Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            IConfiguration config
        )
        {
            // Registers app services
            services.AddScoped<ClassroomDbContextSeed>();

            services.AddScoped<ISieveProcessor, SieveProcessor>();

            services.AddScoped<IClassroomUnitOfWork, ClassroomUnitOfWork>();

            services.AddScoped<IFileReader, FileReader>();

            services.AddScoped<IAnnoucementRepository, AnnoucementRepository>();
            services.AddScoped<IClassroomRepository, ClassroomRepository>();
            services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
            services.AddScoped<IStudentRepository, StudentRepository>();
            services.AddScoped<ICourseRepository, CourseRepository>();
            services.AddScoped<IClassroomResourceRepository, ClassroomResourceRepository>();

            // Add cache service
            var redisHost = config["RedisConfig:Host"];
            var redisPort = config["RedisConfig:Port"];
            var redisPassword = config["RedisConfig:Password"];
            var redisSsl = config["RedisConfig:Ssl"];

            var connectionString =
                $"{redisHost}:{redisPort},password={redisPassword},ssl={redisSsl},abortConnect=false";

            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = connectionString;
            });

            services.AddScoped<ICacheRedis, CacheRedis>();
            services.AddScoped<ICourseCacheService, CourseCacheService>();

            // Add Grpc client factory
            services.AddConfiguredGrpcClient<CourseService.CourseServiceClient>(
                config["GrpcResourceUrl"]
            );

            services.AddScoped<IGrpcCourseClient, GrpcCourseClient>();

            return services;
        }
    }
}
