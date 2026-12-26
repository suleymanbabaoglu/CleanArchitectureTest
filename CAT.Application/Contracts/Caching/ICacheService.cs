namespace CAT.Application.Contracts.Caching
{
    public interface ICacheService
    {
        Task<T?> GetAsync<T>(string cacheKey, CancellationToken ct);

        Task<T> AddAsync<T>(string cacheKey, T value, CancellationToken ct, TimeSpan? absoluteExpireTime = null, TimeSpan? unusedExpireTime = null);

        Task<bool> IsAddedAsync(string cacheKey, CancellationToken ct);

        Task<bool> RemoveAsync(string cacheKey, CancellationToken ct);
    }
}
