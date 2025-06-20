using CacheRedis.Cache;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CacheRedis.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddRedisCaching(
            this IServiceCollection services,
            IConfiguration configuration
        )
        {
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

            services.AddScoped<ICacheRedis, Cache.CacheRedis>();

            return services;
        }
    }
}
