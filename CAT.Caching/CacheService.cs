using CAT.Application.Contracts.Caching;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace CAT.Caching
{
    public class CacheService(IDistributedCache distributedCache) : ICacheService
    {
        public async Task<T> AddAsync<T>(string cacheKey, T value, CancellationToken ct, TimeSpan? absoluteExpireTime = null, TimeSpan? unusedExpireTime = null)
        {
            await distributedCache.SetStringAsync(cacheKey, JsonSerializer.Serialize(value), new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = absoluteExpireTime ?? TimeSpan.FromMinutes(60),
                SlidingExpiration = unusedExpireTime ?? TimeSpan.FromMinutes(30)
            }, ct);

            return value;
        }

        public async Task<T?> GetAsync<T>(string cacheKey, CancellationToken ct = default)
        {
            var json = await distributedCache.GetStringAsync(cacheKey, ct);
            return json is null ? default : JsonSerializer.Deserialize<T>(json);
        }

        public async Task<bool> IsAddedAsync(string cacheKey, CancellationToken ct = default)
        {
            var data = await distributedCache.GetStringAsync(cacheKey, ct);
            return data != null;
        }

        public async Task<bool> RemoveAsync(string cacheKey, CancellationToken ct = default)
        {
            var data = await distributedCache.GetStringAsync(cacheKey, ct);
            if (data == null) return false;

            await distributedCache.RemoveAsync(cacheKey, ct);
            return true;
        }
    }
}

