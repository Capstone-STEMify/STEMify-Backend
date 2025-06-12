using Classroom.Application.Interfaces;
using Classroom.Infrastructure.Helpers;
using Classroom.Infrastructure.Persistence;
using Contracts.Abstractions.Persistence;
using Infrastructure.Common;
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
            services.AddScoped<IUnitOfWork, UnitOfWork<ClassroomDbContext>>();
            services.AddScoped<ClassroomDbContextSeed>();
            return services;

        }
    }
}
