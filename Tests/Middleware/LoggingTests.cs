using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using StudyTasksService.Middleware;
using Xunit;

namespace StudyTasksService.Tests.Middleware;

public class LoggingTests
{
    [Fact]
    public async Task RequestLoggingMiddleware_AddsRequestIdAndLogs()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<RequestLoggingMiddleware>>();
        var context = new DefaultHttpContext();
        var requestDelegate = new RequestDelegate((innerContext) => Task.CompletedTask);

        var middleware = new RequestLoggingMiddleware(requestDelegate, loggerMock.Object);

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        Assert.NotNull(context.Items["RequestId"]);
        Assert.NotNull(context.Items["RequestStartTime"]);
    }

    [Fact]
    public async Task RequestTimingMiddleware_AddsTimeToLogsAndHeaders()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<RequestTimingMiddleware>>();
        var context = new DefaultHttpContext();
        context.Items["RequestId"] = "test-request-id";

        var requestDelegate = new RequestDelegate(async (innerContext) =>
        {
            await Task.Delay(10); // Simulate some work
        });

        var middleware = new RequestTimingMiddleware(requestDelegate, loggerMock.Object);

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        Assert.True(context.Response.Headers.ContainsKey("X-Response-Time-Ms"));
        var timeMs = context.Response.Headers["X-Response-Time-Ms"].ToString();
        Assert.True(int.Parse(timeMs) >= 10);
    }

    [Fact]
    public async Task FullPipeline_LogsRequestIdAndTimingForEachRequest()
    {
        // Arrange - создаём полный конвейер
        var loggerLoggingMock = new Mock<ILogger<RequestLoggingMiddleware>>();
        var loggerExceptionMock = new Mock<ILogger<ExceptionHandlingMiddleware>>();
        var loggerTimingMock = new Mock<ILogger<RequestTimingMiddleware>>();

        var context = new DefaultHttpContext();
        context.Request.Path = "/api/tasks";
        context.Request.Method = "GET";

        // Строим конвейер в правильном порядке
        RequestDelegate pipeline = (innerContext) => Task.CompletedTask;

        pipeline = new RequestTimingMiddleware(pipeline, loggerTimingMock.Object).InvokeAsync;
        pipeline = new ExceptionHandlingMiddleware(pipeline, loggerExceptionMock.Object).InvokeAsync;
        pipeline = new RequestLoggingMiddleware(pipeline, loggerLoggingMock.Object).InvokeAsync;

        // Act
        await pipeline(context);

        // Assert - проверяем что RequestId прокинулся через все middleware
        Assert.NotNull(context.Items["RequestId"]);
    }
}