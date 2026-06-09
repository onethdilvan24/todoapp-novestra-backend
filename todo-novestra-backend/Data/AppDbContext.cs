using Microsoft.EntityFrameworkCore;
using todo_novestra_backend.Models;

namespace todo_novestra_backend.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TodoItem> Todos => Set<TodoItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TodoItem>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Id).ValueGeneratedOnAdd();
            entity.Property(t => t.UserId).IsRequired();
            entity.Property(t => t.Title).IsRequired().HasMaxLength(500);
            entity.Property(t => t.Priority).HasDefaultValue("medium");
            entity.HasIndex(t => t.UserId);
        });
    }
}
