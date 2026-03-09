using System.Diagnostics;
using StudyTasksService.Models;

namespace StudyTasksService.Middleware;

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
        // Генерируем идентификатор запроса
        var requestId = Guid.NewGuid().ToString();
        context.TraceIdentifier = requestId;
        context.Items["RequestId"] = requestId;
        context.Items["RequestStartTime"] = DateTime.UtcNow;

        // Логируем входящий запрос
        _logger.LogInformation("Request {RequestId}: {Method} {Path} started at {Time}",
            requestId,
            context.Request.Method,
            context.Request.Path,
            DateTime.UtcNow.ToString("HH:mm:ss.fff"));

        // Запоминаем оригинальный поток ответа
        var originalBodyStream = context.Response.Body;

        using (var responseBody = new MemoryStream())
        {
            context.Response.Body = responseBody;

            try
            {
                await _next(context);

                // Логируем ответ
                responseBody.Seek(0, SeekOrigin.Begin);
                var responseText = await new StreamReader(responseBody).ReadToEndAsync();
                responseBody.Seek(0, SeekOrigin.Begin);

                _logger.LogInformation("Response {RequestId}: Status {StatusCode}, Body: {ResponseBody}",
                    requestId,
                    context.Response.StatusCode,
                    responseText);

                await responseBody.CopyToAsync(originalBodyStream);
            }
            finally
            {
                context.Response.Body = originalBodyStream;
            }
        }
    }
}