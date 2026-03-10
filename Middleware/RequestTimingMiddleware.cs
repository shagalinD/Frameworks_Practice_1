using System.Diagnostics;

namespace StudyTasksService.Middleware;

public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _logger;

    public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestId = context.Items["RequestId"]?.ToString() ?? context.TraceIdentifier;

        // Важно: вызываем следующий middleware до того, как начнем работать с ответом
        await _next(context);

        stopwatch.Stop();
        _logger.LogInformation("Request {RequestId} completed in {ElapsedMs}ms",
            requestId,
            stopwatch.ElapsedMilliseconds);

        // Добавляем время выполнения в заголовки ответа (исправлено предупреждение)
        context.Response.Headers.TryAdd("X-Response-Time-Ms", stopwatch.ElapsedMilliseconds.ToString());
    }
}