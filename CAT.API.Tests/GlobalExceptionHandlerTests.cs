using CAT.API.ExceptionHandlers;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using System.Net;

namespace CAT.API.Tests
{
    public class GlobalExceptionHandlerTests
    {
        [Fact]
        public async Task TryHandleAsync_WhenExceptionOccurs_DoesNotExposeExceptionMessage()
        {
            // Arrange
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();            
            var sut = new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance);

            // Act 
            await sut.TryHandleAsync(context, new Exception("secret-db-host"), default);

            context.Response.Body.Position = 0;
            var body = await new StreamReader(context.Response.Body).ReadToEndAsync();


            // Assert
            Assert.DoesNotContain("secret-db-host", body);
            Assert.Equal(HttpStatusCode.InternalServerError, (HttpStatusCode)context.Response.StatusCode);
        }

    }
}
