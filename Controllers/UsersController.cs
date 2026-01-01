using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.DTOs;
using TaskManager.Api.Models;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private static readonly List<UserItem> Users = [];

    private static UserDto ToDto(UserItem u) => new()
    {
        Id = u.Id,
        DisplayName = u.DisplayName,
        Email = u.Email,
    };
    
    [HttpGet]
    public IActionResult GetAll() => Ok(Users.Select(ToDto));

    [HttpPost]
    public IActionResult Create(CreateUserDto createUserDto)
    {
        if (Users.Any(u => u.Email == createUserDto.Email)) return Conflict("Email already exists.");
        var user = new UserItem
        {
            Id = Users.Count + 1,
            DisplayName = createUserDto.DisplayName,
            Email = createUserDto.Email,
            Password = createUserDto.Password,
        };
        Users.Add(user);
        return CreatedAtAction(nameof(GetById), new {id = user.Id}, ToDto(user));
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user is null) return NotFound();
        return Ok(ToDto(user));
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, UpdateUserDto updatedUser)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user is null) return NotFound();

        if (updatedUser.Email is not null &&
            Users.Any(u => u.Email == updatedUser.Email && u.Id != id))
        {
            return Conflict("Email already exists.");
        }
        
        user.DisplayName = updatedUser.DisplayName;
        user.Email = updatedUser.Email;
        user.Password = updatedUser.Password;
        return Ok(ToDto(user));
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var userToDelete = Users.FirstOrDefault(u => u.Id == id);
        if (userToDelete is null) return NotFound();
        Users.Remove(userToDelete);
        return NoContent();
    }
    
}