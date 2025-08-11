using Business.BusinessServices.AgeRangeBusiness;
using Business.BusinessServices.AnswerBusiness;
using Business.BusinessServices.CategoryBusiness;
using Business.BusinessServices.ClassroomBusiness;
using Business.BusinessServices.ClassroomResourceBusiness;
using Business.BusinessServices.ContentBusiness;
using Business.BusinessServices.CourseBusiness;
using Business.BusinessServices.EnrollmentBusiness;
using Business.BusinessServices.LessonBusiness;
using Business.BusinessServices.NotificationBusiness;
using Business.BusinessServices.QuestionBusiness;
using Business.BusinessServices.QuizBusiness;
using Business.BusinessServices.SectionBusiness;
using Business.BusinessServices.SkillBusiness;
using Business.BusinessServices.StandardBusiness;
using Business.BusinessServices.StudentProgressBusiness;
using Business.BusinessServices.UserBusiness;
using Caching.Cache;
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
            services.AddScoped<ILessonBusiness, LessonBusiness>();
            services.AddScoped<ISectionBusiness, SectionBusiness>();
            services.AddScoped<IContentBusiness, ContentBusiness>();
            services.AddScoped<IQuizBusiness, QuizBusiness>();
            services.AddScoped<IQuestionBusiness, QuestionBusiness>();
            services.AddScoped<IAnswerBusiness, AnswerBusiness>();
            services.AddScoped<IClassroomBusiness, ClassroomBusiness>();
            services.AddScoped<IEnrollmentBusiness, EnrollmentBusiness>();
            services.AddScoped<INotificationBusiness, NotificationBusiness>();
            services.AddScoped<IClassroomResourceBusiness, ClassroomResourceBusiness>();
            services.AddScoped<IStudentProgressBusiness, StudentProgressBusiness>();
            services.AddScoped<IUserBusiness, UserBusiness>();

            var redisHost = configuration["RedisConfig:Host"];
            var redisPort = configuration["RedisConfig:Port"];
            var redisPassword = configuration["RedisConfig:Password"];
            var redisSsl = configuration["RedisConfig:Ssl"];

            var connectionString =
                $"{redisHost}:{redisPort},password={redisPassword},ssl={redisSsl},abortConnect=false";

            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = connectionString;
            });

            services.AddScoped<ICacheRedis, CacheRedis>();

            return services;
        }

        /// <summary>
        /// 🧪 TESTING: Only register Classroom-related business services
        /// Use this method during development when testing only Classroom functionality
        /// </summary>
        public static IServiceCollection AddClassroomBusinessServices(
            this IServiceCollection services,
            IConfiguration configuration
        )
        {
            // Only register Classroom-related business services
            services.AddScoped<IClassroomBusiness, ClassroomBusiness>();
            services.AddScoped<IEnrollmentBusiness, EnrollmentBusiness>();
            services.AddScoped<IClassroomResourceBusiness, ClassroomResourceBusiness>();
            services.AddScoped<IStudentProgressBusiness, StudentProgressBusiness>();

            // Redis cache is still needed for classroom operations
            var redisHost = configuration["RedisConfig:Host"];
            var redisPort = configuration["RedisConfig:Port"];
            var redisPassword = configuration["RedisConfig:Password"];
            var redisSsl = configuration["RedisConfig:Ssl"];

            var connectionString =
                $"{redisHost}:{redisPort},password={redisPassword},ssl={redisSsl},abortConnect=false";

            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = connectionString;
            });

            services.AddScoped<ICacheRedis, CacheRedis>();

            return services;
        }
    }
}
