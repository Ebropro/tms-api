
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // 1. Generate correlation id (short request identifier)
        var correlationId = Guid.NewGuid().ToString("N")[..8];

        // 2. Start timing the request
        var stopwatch = Stopwatch.StartNew();

        // 3. Attach correlation id to response headers (important: BEFORE next)
        context.Response.Headers["X-Correlation-Id"] = correlationId;

        // 4. Log request entry (start of pipeline)
        _logger.LogInformation(
            "[{CorrelationId}] START {Method} {Path}",
            correlationId,
            context.Request.Method,
            context.Request.Path
        );

        // 5. Call next middleware in pipeline (VERY IMPORTANT)
        await _next(context);
        
        // 6. Exit phase
        stopwatch.Stop();
        
        _logger.LogInformation(
            "[{CorrelationId}] END {StatusCode} ({Elapsed} ms)",
            correlationId,
            context.Response.StatusCode,
            stopwatch.ElapsedMilliseconds
        );
    }
}