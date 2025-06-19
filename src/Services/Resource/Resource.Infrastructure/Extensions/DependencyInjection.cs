using Contracts.Abstractions.Services;
using Infrastructure.Abstractions.Services.File;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Resource.Application.Common.Interfaces;
using Resource.Application.Common.Interfaces.Repositories;
using Resource.Infrastructure.Data;
using Resource.Infrastructure.Persistence;
using Resource.Infrastructure.Persistence.Repositories;
using Sieve.Services;

namespace Resource.Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration config)
        {
            // Registers the database context with the DI container
            services.AddDbContext<ResourceDbContext>(opt =>
            {
                opt.UseNpgsql(config.GetConnectionString("DefaultConnection"));
            });
            services.AddScoped<ISieveProcessor, SieveProcessor>();

            services.AddScoped<IResourceUnitOfWork, ResourceUnitOfWork>();

            services.AddScoped<IFileReader, FileReader>();
            services.AddScoped<ResourceDbContextSeed>();
            services.AddScoped<ICourseRepository, CourseRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IAgeRangeRepository, AgeRangeRepository>();
            services.AddScoped<ISkillRepository, SkillRepository>();
            services.AddScoped<IStandardRepository, StandardRepository>();
            services.AddScoped<IAnswerRepository, AnswerRepository>();
            services.AddScoped<ILessonRepository, LessonRepository>();
            services.AddScoped<ISectionRepository, SectionRepository>();
            services.AddScoped<IContentRepository, ContentRepository>();
            services.AddScoped<IQuizRepository, QuizRepository>();
            services.AddScoped<IQuestionRepository, QuestionRepository>();

            return services;
        }
    }
}
