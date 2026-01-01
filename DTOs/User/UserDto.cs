using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.DTOs;

public class UserDto
{
   public int Id { get; set; }
   public string DisplayName { get; set; } = "";
   public string Email { get; set; } = "";
}