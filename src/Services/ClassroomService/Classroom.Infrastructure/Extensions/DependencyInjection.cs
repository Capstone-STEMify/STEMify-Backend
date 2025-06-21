using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Grpc;
using Classroom.Application.Common.Interfaces.Repositories;
using Classroom.Infrastructure.Persistence;
using Classroom.Infrastructure.Persistence.Repositories;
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
            // Registers the database context with the DI container
            //var connectionString = config.GetConnectionString("stemifyclassroom");
            //services.AddDbContext<ClassroomDbContext>(opt =>
            //{
            //    opt.UseNpgsql(connectionString);
            //});

            // Registers app services
            services.AddScoped<ClassroomDbContextSeed>();

            services.AddScoped<ISieveProcessor, SieveProcessor>();

            services.AddScoped<IClassroomUnitOfWork, ClassroomUnitOfWork>();

            services.AddScoped<IFileReader, FileReader>();

            services.AddScoped<IAnnoucementRepository, AnnoucementRepository>();
            services.AddScoped<IClassroomRepository, ClassroomRepository>();
            services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
            services.AddScoped<IStudentRepository, StudentRepository>();

            // Add Grpc client factory
            services.AddConfiguredGrpcClient<CourseService.CourseServiceClient>(
                config["GrpcResourceUrl"]
            );

            services.AddScoped<IGrpcCourseClient, GrpcCourseClient>();

            return services;
        }
    }
}
