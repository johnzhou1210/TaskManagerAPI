using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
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
    private readonly AppDbContext _db;
    public TasksController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.Tasks.AsNoTracking().ToListAsync() );

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _db.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
        return task is null ? NotFound() : Ok(task);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateTaskDto updatedTask)
    {
        var existingTask = await _db.Tasks.FindAsync(id);
        if (existingTask is null) return NotFound();
        existingTask.Title = updatedTask.Title;
        existingTask.IsCompleted = updatedTask.IsCompleted;
        await _db.SaveChangesAsync();
        return Ok(existingTask);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskDto dto)
    {
        var task = new TaskItem
        {
            Title = dto.Title,
            IsCompleted = dto.IsCompleted,
        };
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new {id = task.Id}, task);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existingTask = await _db.Tasks.FindAsync(id);
        if (existingTask is null) return NotFound();
        _db.Tasks.Remove(existingTask);
        await _db.SaveChangesAsync();
        return NoContent();
    }
    
}