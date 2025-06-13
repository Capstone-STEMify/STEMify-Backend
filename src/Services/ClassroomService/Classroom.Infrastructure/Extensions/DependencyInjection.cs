using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Repositories;
using Classroom.Application.Interfaces;
using Classroom.Infrastructure.Data;
using Classroom.Infrastructure.Helpers;
using Classroom.Infrastructure.Persistence;
using Classroom.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sieve.Services;

namespace Classroom.Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration config)
        {
            // Registers the database context with the DI container
            services.AddDbContext<ClassroomDbContext>(opt =>
            {
                opt.UseNpgsql(config.GetConnectionString("stemifyclassroom"));
            });

            // Registers app services
            services.AddScoped<ClassroomDbContextSeed>();


            services.AddScoped<ISieveProcessor, SieveProcessor>();

            services.AddScoped<IClassroomUnitOfWork, ClassroomUnitOfWork>();

            services.AddScoped<IFileReader, FileReader>();

            services.AddScoped<IAnnoucementRepository, AnnoucementRepository>();
            services.AddScoped<IClassroomRepository, ClassroomRepository>();
            return services;

        }
    }
}
