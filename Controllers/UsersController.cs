using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.DTOs;
using TaskManager.Api.Models;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;
    public UsersController(AppDbContext db) => _db = db;

    private static UserDto ToDto(UserItem u) => new()
    {
        Id = u.Id,
        DisplayName = u.DisplayName,
        Email = u.Email,
    };
    
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok((await _db.Users.AsNoTracking().ToListAsync()).Select(ToDto));

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserDto createUserDto)
    {
        if (await _db.Users.AnyAsync(u => u.Email == createUserDto.Email)) return Conflict("Email already exists.");
        var user = new UserItem
        {
            DisplayName = createUserDto.DisplayName,
            Email = createUserDto.Email,
            Password = createUserDto.Password,
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new {id = user.Id}, ToDto(user));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        if (user is null) return NotFound();
        return Ok(ToDto(user));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateUserDto updatedUser)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null) return NotFound();

        if (updatedUser.Email is not null &&
            await _db.Users.AnyAsync(u => u.Email == updatedUser.Email && u.Id != id))
        {
            return Conflict("Email already exists.");
        }
        
        user.DisplayName = updatedUser.DisplayName;
        user.Email = updatedUser.Email;
        user.Password = updatedUser.Password;
        await _db.SaveChangesAsync();
        return Ok(ToDto(user));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userToDelete = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (userToDelete is null) return NotFound();
        _db.Users.Remove(userToDelete);
        await _db.SaveChangesAsync();
        return NoContent();
    }
    
}