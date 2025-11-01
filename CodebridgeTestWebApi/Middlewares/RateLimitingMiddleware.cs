using Microsoft.Extensions.Options;

namespace CodebridgeTestWebApi.Middlewares
{
    public class RateLimitOptions
    {
        public int RequestsPerSecond { get; set; } = 10;
    }

    public class RateLimitingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RateLimitingMiddleware> _logger;
        private readonly int _limit;

        private static long _currentWindow = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        private static int _currentCount = 0;
        private static readonly object _lock = new object();

        public RateLimitingMiddleware(RequestDelegate next, IOptions<RateLimitOptions> rateLimitOptions, ILogger<RateLimitingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
            _limit = Math.Max(1, rateLimitOptions.Value.RequestsPerSecond);
        }

        public async Task Invoke(HttpContext httpContext)
        {
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            lock (_lock)
            {
                if (now != _currentWindow)
                {
                    _currentWindow = now;
                    _currentCount = 0;
                }

                _currentCount++;
                if (_currentCount > _limit)
                {
                    _logger.LogWarning("Rate limit exceeded: {Count} > {Limit}", _currentCount, _limit);
                    throw new TooManyRequestsException("Too many requests");
                }
            }

            await _next(httpContext);
        }
    }
}
