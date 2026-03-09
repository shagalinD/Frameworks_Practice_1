using StudyTasksService.Models;
using StudyTasksService.Services;
using Xunit;

namespace StudyTasksService.Tests.Domain;

public class TaskValidationTests
{
    [Fact]
    public void CreateTask_WithEmptyTitle_ThrowsArgumentException()
    {
        // Arrange
        var repository = new TaskRepository();
        var task = new StudyTask
        {
            Title = "",
            Description = "Some description",
            Difficulty = 3
        };

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => repository.Add(task));
        Assert.Contains("Title", exception.Message);
    }

    [Fact]
    public void CreateTask_WithDifficultyLessThan1_ThrowsArgumentException()
    {
        // Arrange
        var repository = new TaskRepository();
        var task = new StudyTask
        {
            Title = "Valid Title",
            Description = "Some description",
            Difficulty = 0
        };

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => repository.Add(task));
        Assert.Contains("Difficulty", exception.Message);
    }

    [Fact]
    public void CreateTask_WithDifficultyGreaterThan5_ThrowsArgumentException()
    {
        // Arrange
        var repository = new TaskRepository();
        var task = new StudyTask
        {
            Title = "Valid Title",
            Description = "Some description",
            Difficulty = 6
        };

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => repository.Add(task));
        Assert.Contains("Difficulty", exception.Message);
    }

    [Fact]
    public void CreateTask_WithValidData_SetsIdAndCreatedAt()
    {
        // Arrange
        var repository = new TaskRepository();
        var task = new StudyTask
        {
            Title = "Learn Testing",
            Description = "Write unit tests",
            Difficulty = 2
        };

        // Act
        var created = repository.Add(task);

        // Assert
        Assert.True(created.Id > 0);
        Assert.NotEqual(default, created.CreatedAt);
        Assert.Equal("Learn Testing", created.Title);
    }
}