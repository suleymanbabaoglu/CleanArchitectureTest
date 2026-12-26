using CAT.API.ExceptionHandlers;
using CAT.Caching;
using CAT.Application.Contracts.Caching;
using Microsoft.Extensions.Configuration;

namespace CAT.API.Extensions
{
    public static class CachingExtensions
    {
        public static IServiceCollection AddCachingExt(this IServiceCollection services, IConfiguration configuration)
        {
            var redisConnection = configuration.GetConnectionString("Redis");
            
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnection;
            });
            
            services.AddScoped<ICacheService, CacheService>();
            
            services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddExceptionHandler<CriciticalExceptionHandler>();

            return services;
        }
    }
}
