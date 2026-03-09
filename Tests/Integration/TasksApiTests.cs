using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StudyTasksService.Controllers;
using StudyTasksService.Middleware;
using StudyTasksService.Models;
using StudyTasksService.Services;
using Xunit;

namespace StudyTasksService.Tests.Integration;

public class TasksApiTests : IDisposable
{
    private readonly TestServer _server;
    private readonly HttpClient _client;
    private readonly TaskRepository _repository;

    public TasksApiTests()
    {
        _repository = new TaskRepository();

        // Настраиваем тестовый сервер
        var hostBuilder = new HostBuilder()
            .ConfigureWebHost(webHost =>
            {
                webHost.UseTestServer();
                webHost.ConfigureServices(services =>
                {
                    services.AddControllers();
                    services.AddSingleton<ITaskRepository>(_repository);
                });
                webHost.Configure(app =>
                {
                    // Настраиваем middleware в правильном порядке
                    app.UseMiddleware<RequestLoggingMiddleware>();
                    app.UseMiddleware<ExceptionHandlingMiddleware>();
                    app.UseMiddleware<RequestTimingMiddleware>();
                    app.UseRouting();
                    app.UseEndpoints(endpoints =>
                    {
                        endpoints.MapControllers();
                    });
                });
            });

        var host = hostBuilder.Start();
        _server = host.GetTestServer();
        _client = _server.CreateClient();
    }

    [Fact]
    public async Task GetItems_ReturnsSuccessStatusCode()
    {
        // Act
        var response = await _client.GetAsync("/api/tasks");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CreateItem_ThenGetById_ReturnsCreatedItem()
    {
        // Arrange
        var newTask = new
        {
            Title = "Integration Test Task",
            Description = "Testing create and get",
            Difficulty = 3,
            IsCompleted = false
        };

        // Act - Create
        var createResponse = await _client.PostAsJsonAsync("/api/tasks", newTask);
        createResponse.EnsureSuccessStatusCode();

        var created = await createResponse.Content.ReadFromJsonAsync<StudyTask>();
        Assert.NotNull(created);
        Assert.True(created.Id > 0);

        // Act - Get by id
        var getResponse = await _client.GetAsync($"/api/tasks/{created.Id}");
        getResponse.EnsureSuccessStatusCode();

        var retrieved = await getResponse.Content.ReadFromJsonAsync<StudyTask>();

        // Assert
        Assert.NotNull(retrieved);
        Assert.Equal(created.Id, retrieved.Id);
        Assert.Equal(newTask.Title, retrieved.Title);
        Assert.Equal(newTask.Difficulty, retrieved.Difficulty);
    }

    [Fact]
    public async Task GetItem_WithNonExistentId_ReturnsConsistentErrorResponse()
    {
        // Arrange
        var nonExistentId = 99999;

        // Act
        var response = await _client.GetAsync($"/api/tasks/{nonExistentId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.NotNull(error);
        Assert.Equal("NOT_FOUND", error.ErrorCode);
        Assert.Contains(nonExistentId.ToString(), error.Message);
        Assert.False(string.IsNullOrEmpty(error.RequestId));
        Assert.NotEqual(default, error.Timestamp);
    }

    [Fact]
    public async Task CreateItem_WithInvalidData_ReturnsConsistentErrorResponse()
    {
        // Arrange - Empty title
        var invalidTask = new
        {
            Title = "",
            Description = "Should fail",
            Difficulty = 3
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/tasks", invalidTask);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.NotNull(error);
        Assert.Equal("INVALID_ARGUMENT", error.ErrorCode);
        Assert.Contains("Title", error.Message);
        Assert.False(string.IsNullOrEmpty(error.RequestId));
    }

    public void Dispose()
    {
        _client?.Dispose();
        _server?.Dispose();
    }
}