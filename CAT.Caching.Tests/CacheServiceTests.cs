using CAT.Application.Contracts.Caching;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace CAT.Caching.Tests
{
    public class CacheServiceTests
    {
        private readonly IDistributedCache _cache =
            new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        private readonly ICacheService _sut;
        private readonly ILogger<CacheService> _logger = Substitute.For<ILogger<CacheService>>();

        public CacheServiceTests()
        {
            _sut = new CacheService(_cache, _logger);
        }

        private CacheService CreateSutWithBrokenCache(Exception exception)
        {
            var cache = Substitute.For<IDistributedCache>();
            cache.GetAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
                .Returns(Task.FromException<byte[]?>(exception));
            cache.SetAsync(Arg.Any<string>(), Arg.Any<byte[]>(), Arg.Any<DistributedCacheEntryOptions>(), Arg.Any<CancellationToken>())
                .Returns(Task.FromException(exception));
            return new CacheService(cache, _logger);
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
        public async Task AddAsync_WhenCacheFails_LogsAndReturnsValue()
        {
            var sut = CreateSutWithBrokenCache(new InvalidOperationException("Redis is down"));

            var result = await sut.AddAsync("Key", "value", default);

            Assert.Equal("value", result);
            Assert.Single(_logger.ReceivedCalls());
        }

        [Fact]
        public async Task IsAddedAsync_WhenCacheFails_LogsAndReturnsFalse()
        {
            var sut = CreateSutWithBrokenCache(new InvalidOperationException("Redis is down"));

            var result = await sut.IsAddedAsync("Key", default);

            Assert.False(result);
            Assert.Single(_logger.ReceivedCalls());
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

        [Fact]
        public async Task GetAsync_WhenCacheFails_LogsAndReturnsNull()
        {
            var sut = CreateSutWithBrokenCache(new InvalidOperationException("Redis is down"));

            var result = await sut.GetAsync<string>("Key", default);

            Assert.Null(result);
            Assert.Single(_logger.ReceivedCalls());
        }

        [Fact]
        public async Task GetAsync_WhenRequestCancelled_DoesNotLogAndThrows()
        {
            var sut = CreateSutWithBrokenCache(new OperationCanceledException("Request cancelled"));

            await Assert.ThrowsAsync<OperationCanceledException>(() => sut.GetAsync<string>("Key", default));
            Assert.Empty(_logger.ReceivedCalls());
        }

        [Fact]
        public async Task GetAsync_WhenValueWasAdded_ReturnsValue()
        {
            await _sut.AddAsync("Key", "value", default);

            var result = await _sut.GetAsync<string>("Key", default);

            Assert.Equal("value", result);
        }

        [Fact]
        public async Task RemoveAsync_WhenCacheFails_LogsAndReturnsFalse()
        {
            var sut = CreateSutWithBrokenCache(new InvalidOperationException("Redis is down"));

            var result = await sut.RemoveAsync("Key", default);

            Assert.False(result);
            Assert.Single(_logger.ReceivedCalls());
        }

        [Fact]
        public async Task AddAsync_WhenRequestCancelled_DoesNotLogAndThrows()
        {
            var sut = CreateSutWithBrokenCache(new OperationCanceledException("Request cancelled"));

            await Assert.ThrowsAsync<OperationCanceledException>(() => sut.AddAsync("Key", "value", default));
            Assert.Empty(_logger.ReceivedCalls());
        }

        [Fact]
        public async Task RemoveAsync_WhenRequestCancelled_DoesNotLogAndThrows()
        {
            var sut = CreateSutWithBrokenCache(new OperationCanceledException("Request cancelled"));

            await Assert.ThrowsAsync<OperationCanceledException>(() => sut.RemoveAsync("Key", default));
            Assert.Empty(_logger.ReceivedCalls());
        }

        [Fact]
        public async Task IsAddedAsync_WhenRequestCancelled_DoesNotLogAndThrows()
        {
            var sut = CreateSutWithBrokenCache(new OperationCanceledException("Request cancelled"));

            await Assert.ThrowsAsync<OperationCanceledException>(() => sut.IsAddedAsync("Key", default));
            Assert.Empty(_logger.ReceivedCalls());
        }
    }
}