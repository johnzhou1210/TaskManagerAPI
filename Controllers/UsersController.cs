using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.Models;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    public static readonly List<UserItem> Users;
    
    [HttpGet]
    public IActionResult GetAll() => Ok(Users);

    [HttpPost]
    public IActionResult Create(UserItem user)
    {
        user.Id = Users.Count + 1;
        Users.Add(user);
        return Ok(user);
    }
}