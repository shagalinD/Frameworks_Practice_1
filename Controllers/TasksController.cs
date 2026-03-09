using Microsoft.AspNetCore.Mvc;
using StudyTasksService.Models;
using StudyTasksService.Services;

namespace StudyTasksService.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskRepository _repository;

    public TasksController(ITaskRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public ActionResult<IEnumerable<StudyTask>> GetAll()
    {
        return Ok(_repository.GetAll());
    }

    [HttpGet("{id}")]
    public ActionResult<StudyTask> GetById(int id)
    {
        var task = _repository.GetById(id);
        if (task == null)
        {
            throw new KeyNotFoundException($"Task with id {id} not found");
        }
        return Ok(task);
    }

    [HttpPost]
    public ActionResult<StudyTask> Create([FromBody] StudyTask task)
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

        var createdTask = _repository.Add(task);
        return CreatedAtAction(nameof(GetById), new { id = createdTask.Id }, createdTask);
    }
}