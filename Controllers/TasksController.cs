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
        // Валидация теперь только в репозитории
        var createdTask = _repository.Add(task);
        return CreatedAtAction(nameof(GetById), new { id = createdTask.Id }, createdTask);
    }
}