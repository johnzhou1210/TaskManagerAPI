using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.DTOs;
using TaskManager.Api.Models;

namespace TaskManager.Api.Controllers;

/*
 * REST API response guide
 * GET      Ok() [200]
 * POST     CreatedAtAction() [201]
 * PUT      Ok() or NoContent()
 * DELETE   NoContent() [204]
 */


[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private static readonly List<TaskItem> Tasks = [];

    [HttpGet]
    public IActionResult GetAll() => Ok(Tasks);

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var task = Tasks.FirstOrDefault(t => t.Id == id);
        return task is null ? NotFound() : Ok(task);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, TaskItem updatedTask)
    {
        var existingTask = Tasks.FirstOrDefault(t => t.Id == id);
        if (existingTask is null) return NotFound();
        existingTask.Title = updatedTask.Title;
        existingTask.IsCompleted = updatedTask.IsCompleted;
        return Ok(existingTask);
    }

    [HttpPost]
    public IActionResult Create(CreateTaskDto dto)
    {
        var task = new TaskItem
        {
            Id = Tasks.Count + 1,
            Title = dto.Title,
            IsCompleted = dto.IsCompleted,
        };
        Tasks.Add(task);
        return CreatedAtAction(nameof(GetById), new {id = task.Id}, task);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var existingTask = Tasks.FirstOrDefault(t => t.Id == id);
        if (existingTask is null) return NotFound();
        Tasks.Remove(existingTask);
        return NoContent();
    }
    
}