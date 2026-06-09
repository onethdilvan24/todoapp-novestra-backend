using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using todo_novestra_backend.Data;
using todo_novestra_backend.Models;

namespace todo_novestra_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TodosController(AppDbContext db) : ControllerBase
{
    private string UserId => User.FindFirst("sub")?.Value
        ?? throw new InvalidOperationException("sub claim not found in token");

    // GET /api/todos
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var todos = await db.Todos
            .Where(t => t.UserId == UserId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return Ok(todos);
    }

    // GET /api/todos/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var todo = await db.Todos.FirstOrDefaultAsync(t => t.Id == id && t.UserId == UserId);
        if (todo is null) return NotFound();
        return Ok(todo);
    }

    // POST /api/todos
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTodoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            return BadRequest(new { error = "Title is required." });

        var todo = new TodoItem
        {
            UserId = UserId,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Priority = request.Priority,
        };

        db.Todos.Add(todo);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
    }

    // PUT /api/todos/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTodoRequest request)
    {
        var todo = await db.Todos.FirstOrDefaultAsync(t => t.Id == id && t.UserId == UserId);
        if (todo is null) return NotFound();

        if (request.Title is not null) todo.Title = request.Title.Trim();
        if (request.Description is not null) todo.Description = request.Description.Trim();
        if (request.Completed is not null) todo.Completed = request.Completed.Value;
        if (request.Priority is not null) todo.Priority = request.Priority;

        await db.SaveChangesAsync();
        return Ok(todo);
    }

    // DELETE /api/todos/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var todo = await db.Todos.FirstOrDefaultAsync(t => t.Id == id && t.UserId == UserId);
        if (todo is null) return NotFound();

        db.Todos.Remove(todo);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
