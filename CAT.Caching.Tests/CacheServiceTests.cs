using CAT.Application.Contracts.Caching;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace CAT.Caching.Tests
{
    public class CacheServiceTests
    {
        private readonly IDistributedCache _cache =
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        private readonly ICacheService _sut;

        public CacheServiceTests()
        {
            _sut = new CacheService(_cache);
        }


        [Fact]
        public async Task RemoveAsync_WhenKeyDoesNotExist_ReturnsFalse()
        {
            // Act
            var result = await _sut.RemoveAsync("Key", default);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task RemoveAsync_WhenKeyExists_RemovesKeyAndReturnsTrue()
        {
            // Arrange
            await _cache.SetStringAsync("Key", "value");
            // Act
            var result = await _sut.RemoveAsync("Key", default);

            // Assert
            Assert.True(result);
            Assert.Null(await _cache.GetStringAsync("Key"));
        }

        [Fact]
        public async Task AddAsync_WhenCacheWriteFails_ThrowsException()
        {
            var cache = Substitute.For<IDistributedCache>();
            cache.SetAsync(Arg.Any<string>(), Arg.Any<byte[]>(), Arg.Any<DistributedCacheEntryOptions>(), Arg.Any<CancellationToken>())
                .Returns(Task.FromException(new InvalidOperationException("Redis is down")));
            var sut = new CacheService(cache);


            await Assert.ThrowsAsync<InvalidOperationException>(() => sut.AddAsync("Key", "value", default));
        }

        [Fact]
        public async Task IsAddedAsync_WhenCacheReadFails_ThrowsOriginalException()
        {
            var cache = Substitute.For<IDistributedCache>();
            cache.GetAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
                .Returns(Task.FromException<byte[]?>(new InvalidOperationException("Redis is down")));
            var sut = new CacheService(cache);

            await Assert.ThrowsAsync<InvalidOperationException>(() => sut.IsAddedAsync("Key", default));
        }

        [Fact]
        public async Task IsAddedAsync_WhenKeyExists_ReturnsTrue()
        {
            // Arrange
            await _cache.SetStringAsync("Key", "value");
            
            // Act
            var result = await _sut.IsAddedAsync("Key", default);

            //Assert
            Assert.True(result);
        }

        [Fact]
        public async Task IsAddedAsync_WhenKeyDoesNotExist_ReturnsFalse()
        {            
            // Act
            var result = await _sut.IsAddedAsync("Key", default);

            //Assert
            Assert.False(result);
        }
    }
}