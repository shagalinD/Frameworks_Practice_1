using StudyTasksService.Models;

namespace StudyTasksService.Services;

public interface ITaskRepository
{
    IEnumerable<StudyTask> GetAll();
    StudyTask? GetById(int id);
    StudyTask Add(StudyTask task);
    bool Exists(int id);
}

public class TaskRepository : ITaskRepository
{
    private readonly List<StudyTask> _tasks = new();
    private int _nextId = 1;

    public TaskRepository()
    {
        // Добавим несколько тестовых задач
        _tasks.Add(new StudyTask
        {
            Id = _nextId++,
            Title = "Изучить C# основы",
            Description = "Пройти курс по основам C#",
            Difficulty = 2,
            CreatedAt = DateTime.UtcNow,
            IsCompleted = false
        });

        _tasks.Add(new StudyTask
        {
            Id = _nextId++,
            Title = "Создать веб-сервис",
            Description = "Реализовать ASP.NET Core приложение",
            Difficulty = 3,
            CreatedAt = DateTime.UtcNow,
            IsCompleted = false
        });
    }

    public IEnumerable<StudyTask> GetAll() => _tasks;

    public StudyTask? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);

    public StudyTask Add(StudyTask task)
    {
        // Валидация входных данных
        if (string.IsNullOrWhiteSpace(task.Title))
        {
            throw new ArgumentException("Title is required and cannot be empty");
        }

        if (task.Difficulty < 1 || task.Difficulty > 5)
        {
            throw new ArgumentException("Difficulty must be between 1 and 5");
        }

        task.Id = _nextId++;
        task.CreatedAt = DateTime.UtcNow;
        _tasks.Add(task);
        return task;
    }

    public bool Exists(int id) => _tasks.Any(t => t.Id == id);
}