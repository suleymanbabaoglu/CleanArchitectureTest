using CAT.API.ExceptionHandlers;
using CAT.API.Extensions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace CAT.API.Tests
{
    public class ExceptionHandlerExtensionsTests
    {
        [Fact]
        public void AddExceptionHandlerExt_WhenCalled_RegistersCriticalHandlerBeforeGlobalHandler()
        {
            // Arrange
            var services = new ServiceCollection();
            services.AddLogging();

            // Act
            services.AddExceptionHandlerExt();

            // Assert
            using var provider = services.BuildServiceProvider();
            var handlers = provider.GetServices<IExceptionHandler>().ToList();
            Assert.Collection(handlers,
                h => Assert.IsType<CriciticalExceptionHandler>(h),
                h => Assert.IsType<GlobalExceptionHandler>(h));
        }
    }
}
