using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.DTOs;

public class CreateTaskDto
{
    [Required]
    public string Title { get; set; } = "";
    public bool IsCompleted { get; set; }
}