using CAT.Application.Contracts.Caching;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace CAT.Caching
{
    public class CacheService(IDistributedCache distributedCache, ILogger<CacheService> logger) : ICacheService
    {
        private readonly ILogger _logger = logger;

        public async Task<T> AddAsync<T>(string cacheKey, T value, CancellationToken ct, TimeSpan? absoluteExpireTime = null, TimeSpan? unusedExpireTime = null)
        {
            var jsonSerialized = JsonSerializer.Serialize(value);
            try
            {
                await distributedCache.SetStringAsync(cacheKey, jsonSerialized, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = absoluteExpireTime ?? TimeSpan.FromMinutes(60),
                    SlidingExpiration = unusedExpireTime ?? TimeSpan.FromMinutes(30)
                }, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(ex, "Cache write failed for key {CacheKey}", cacheKey);
            }
            return value;
        }

        public async Task<T?> GetAsync<T>(string cacheKey, CancellationToken ct = default)
        {
            try
            {
                var json = await distributedCache.GetStringAsync(cacheKey, ct);
                return json is null ? default : JsonSerializer.Deserialize<T>(json);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(ex, "Cache read failed for key {CacheKey}", cacheKey);
                return default;
            }
        }

        public async Task<bool> IsAddedAsync(string cacheKey, CancellationToken ct = default)
        {
            try
            {
                var data = await distributedCache.GetStringAsync(cacheKey, ct);
                return data != null;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(ex, "Cache read failed for key {CacheKey}", cacheKey);
                return false;
            }
        }

        public async Task<bool> RemoveAsync(string cacheKey, CancellationToken ct = default)
        {
            try
            {
                var data = await distributedCache.GetStringAsync(cacheKey, ct);
                if (data == null) return false;

                await distributedCache.RemoveAsync(cacheKey, ct);
                return true;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(ex, "Cache remove failed for key {CacheKey}", cacheKey);
                return false;
            }
        }
    }
}

