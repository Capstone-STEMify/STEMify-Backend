using Classroom.Application.Interfaces;
using Classroom.Infrastructure.Helpers;
using Classroom.Infrastructure.Persistence;
using Classroom.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            services.AddScoped<IFileReader, FileReader>();
            services.AddScoped<ClassroomDbContextSeed>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;

        }
    }
}
