using System.Diagnostics;

namespace BlazorApp1.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(">> {Method} {Path} | IP: {IP} | {Time}",
                context.Request.Method,
                context.Request.Path,
                context.Connection.RemoteIpAddress,
                DateTime.Now.ToString("HH:mm:ss"));

            await _next(context);

            stopwatch.Stop();

            var level = context.Response.StatusCode >= 400
                ? LogLevel.Warning
                : LogLevel.Information;

            _logger.Log(level, "<< {Method} {Path} | Status: {Status} | Czas: {Elapsed}ms",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds);
        }
    }
}
