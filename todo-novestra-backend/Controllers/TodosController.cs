using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;
using todo_novestra_backend.Models;

namespace todo_novestra_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TodosController : ControllerBase
{
    // In-memory store keyed by Auth0 user ID (sub claim).
    // Replace with a real database (e.g. EF Core + PostgreSQL) in production.
    private static readonly ConcurrentDictionary<string, List<TodoItem>> _store = new();

    private string UserId => User.FindFirst("sub")?.Value
        ?? throw new InvalidOperationException("sub claim not found in token");

    private List<TodoItem> UserTodos => _store.GetOrAdd(UserId, _ => []);

    // GET /api/todos
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(UserTodos.OrderByDescending(t => t.CreatedAt));
    }

    // GET /api/todos/{id}
    [HttpGet("{id}")]
    public IActionResult GetById(string id)
    {
        var todo = UserTodos.FirstOrDefault(t => t.Id == id);
        if (todo is null) return NotFound();
        return Ok(todo);
    }

    // POST /api/todos
    [HttpPost]
    public IActionResult Create([FromBody] CreateTodoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            return BadRequest(new { error = "Title is required." });

        var todo = new TodoItem
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Priority = request.Priority,
        };

        UserTodos.Add(todo);
        return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
    }

    // PUT /api/todos/{id}
    [HttpPut("{id}")]
    public IActionResult Update(string id, [FromBody] UpdateTodoRequest request)
    {
        var todo = UserTodos.FirstOrDefault(t => t.Id == id);
        if (todo is null) return NotFound();

        if (request.Title is not null) todo.Title = request.Title.Trim();
        if (request.Description is not null) todo.Description = request.Description.Trim();
        if (request.Completed is not null) todo.Completed = request.Completed.Value;
        if (request.Priority is not null) todo.Priority = request.Priority;

        return Ok(todo);
    }

    // DELETE /api/todos/{id}
    [HttpDelete("{id}")]
    public IActionResult Delete(string id)
    {
        var todo = UserTodos.FirstOrDefault(t => t.Id == id);
        if (todo is null) return NotFound();

        UserTodos.Remove(todo);
        return NoContent();
    }
}
