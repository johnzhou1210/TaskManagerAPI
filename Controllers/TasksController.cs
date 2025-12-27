using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.Models;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private static readonly List<TaskItem> Tasks = [];

    [HttpGet]
    public IActionResult GetAll() => Ok(Tasks);

    [HttpGet("{id}")]
    public IActionResult GetById(int id) => Ok(Tasks.FirstOrDefault(t => t.Id == id));

    [HttpPut("{id}")]
    public IActionResult Update(int id, TaskItem updatedTask)
    {
        var existingTask = Tasks.FirstOrDefault(t => t.Id == id);
        if (existingTask == null) return NotFound();
        existingTask.Title = updatedTask.Title;
        existingTask.IsCompleted = updatedTask.IsCompleted;
        return Ok(existingTask);
    }

    [HttpPost]
    public IActionResult Create(TaskItem task)
    {
        task.Id = Tasks.Count + 1;
        Tasks.Add(task);
        return CreatedAtAction(nameof(GetById), new {id = task.Id}, task);
    }
}