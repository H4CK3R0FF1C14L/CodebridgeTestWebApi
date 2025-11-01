using System.Data;
using System.Text.Json;

namespace CodebridgeTestWebApi.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (JsonException jsonException)
            {
                _logger.LogWarning(jsonException, "Invalid JSON");
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                await httpContext.Response.WriteAsJsonAsync(new { error = "Invalid JSON payload" });
            }
            catch (DuplicateNameException duplicateNameException)
            {
                _logger.LogWarning(duplicateNameException, "Duplicate");
                httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
                await httpContext.Response.WriteAsJsonAsync(new { error = duplicateNameException.Message });
            }
            catch (ArgumentException argumentException)
            {
                _logger.LogWarning(argumentException, "Bad request");
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                await httpContext.Response.WriteAsJsonAsync(new { error = argumentException.Message });
            }
            catch (TooManyRequestsException tooManyRequestsException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await httpContext.Response.WriteAsJsonAsync(new { error = tooManyRequestsException.Message });
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Unhandled error");
                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await httpContext.Response.WriteAsJsonAsync(new { error = "An unexpected error occurred" });
            }
        }
    }

    public class TooManyRequestsException : Exception
    {
        public TooManyRequestsException(string message) : base(message) { }
    }
}
