using CAT.API.ExceptionHandlers;
using CAT.Domain.Exceptions;
using Microsoft.AspNetCore.Http;

namespace CAT.API.Tests
{
    public class CriticalExceptionHandlerTests
    {
        [Fact]
        public async Task TryHandleAsync_WhenExceptionIsCritical_ReturnsFalse()
        {
            // Arrange
            var sut = new CriciticalExceptionHandler();

            // Act
            var result = await sut.TryHandleAsync(new DefaultHttpContext(), new CriticalException("disk full"), default);

            // Assert
            Assert.False(result);
        }
    }
}
