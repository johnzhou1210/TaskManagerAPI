namespace TaskManager.Api.Models;

public class UserItem
{
    public int Id { get; set; }
    public string DisplayName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    
    public int TasksCompleted { get; set; } = 0;
    public int TasksCreated { get; set; } = 0;
}