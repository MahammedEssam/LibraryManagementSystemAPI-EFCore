using LibraryManagement.DAL.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace LibraryManagement.API.Middleware
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (exception is BusinessException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                await httpContext.Response.WriteAsJsonAsync(
                    new { Message = exception.Message },
                    cancellationToken);
                return true;
            }

            _logger.LogError(exception, "Unhandled exception occurred.");

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await httpContext.Response.WriteAsJsonAsync(
                new { Message = "حدث خطأ غير متوقع في الخادم." },
                cancellationToken);

            return true;
        }
    }
}