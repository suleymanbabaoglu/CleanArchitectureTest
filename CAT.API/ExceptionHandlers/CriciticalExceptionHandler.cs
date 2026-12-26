using CAT.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace CAT.API.ExceptionHandlers
{
    public class CriciticalExceptionHandler : IExceptionHandler
    {
        public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is CriticalException)
            {
                Console.WriteLine($"Critical exception occurred: {exception.Message}");
                return new ValueTask<bool>(true);
            }

            return new ValueTask<bool>(false);
        }
    }
}
