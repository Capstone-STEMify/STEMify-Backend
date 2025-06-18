using Business.BusinessServices.AgeRangeBusiness;
using Business.BusinessServices.CategoryBusiness;
using Business.BusinessServices.ClassroomBusiness;
using Business.BusinessServices.ClassroomBusiness;
using Business.BusinessServices.CourseBusiness;
using Business.BusinessServices.EnrollmentBusiness;
using Business.BusinessServices.SkillBusiness;
using Business.BusinessServices.StandardBusiness;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Business.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessServices(
            this IServiceCollection services,
            IConfiguration configuration
        )
        {
            services.AddScoped<ICourseBusiness, CourseBusiness>();
            services.AddScoped<ICategoryBusiness, CategoryBusiness>();
            services.AddScoped<IAgeRangeBusiness, AgeRangeBusiness>();
            services.AddScoped<ISkillBusiness, SkillBusiness>();
            services.AddScoped<IStandardBusiness, StandardBusiness>();
            services.AddScoped<IClassroomBusiness, ClassroomBusiness>();
            services.AddScoped<IEnrollmentBusiness, EnrollmentBusiness>();

            return services;
        }
    }
}
