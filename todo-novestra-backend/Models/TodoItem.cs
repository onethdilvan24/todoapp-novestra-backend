using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace todo_novestra_backend.Models;

public class TodoItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool Completed { get; set; }

    public string Priority { get; set; } = "medium";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class CreateTodoRequest
{
    [Required]
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Priority { get; set; } = "medium";
}

public class UpdateTodoRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public bool? Completed { get; set; }
    public string? Priority { get; set; }
}
