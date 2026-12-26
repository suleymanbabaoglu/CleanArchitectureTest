using CAT.Application.Contracts.Caching;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace CAT.Caching
{
    public class CacheService(IDistributedCache distributedCache) : ICacheService
    {
        public Task<T> AddAsync<T>(string cacheKey, T value, CancellationToken ct, TimeSpan? absoluteExpireTime = null, TimeSpan? unusedExpireTime = null)
        {
            distributedCache.SetStringAsync(cacheKey, JsonSerializer.Serialize(value), new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = absoluteExpireTime ?? TimeSpan.FromMinutes(60),
                SlidingExpiration = unusedExpireTime ?? TimeSpan.FromMinutes(30)
            }, ct);

            return Task.FromResult(value);
        }

        public async Task<T?> GetAsync<T>(string cacheKey, CancellationToken ct = default)
        {
            var json = await distributedCache.GetStringAsync(cacheKey, ct);
            return json is null ? default : JsonSerializer.Deserialize<T>(json);
        }

        public Task<bool> IsAddedAsync(string cacheKey, CancellationToken ct = default)
        {
            var data = distributedCache.GetStringAsync(cacheKey, ct);
            return Task.FromResult(data.Result != null);
        }

        public Task<bool> RemoveAsync(string cacheKey, CancellationToken ct = default)
        {
            var data = distributedCache.GetStringAsync(cacheKey, ct);
            if (data == null) return Task.FromResult(false);

            distributedCache.Remove(cacheKey);
            return Task.FromResult(true);
        }
    }
}

