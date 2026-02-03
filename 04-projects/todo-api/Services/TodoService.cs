using TodoApi.Models;

namespace TodoApi.Services;

public class TodoService : ITodoService
{
    private readonly List<Todo> _todos = new();
    private int _nextId = 1;

    public TodoService()
    {
        // Seed with sample data
        _todos.Add(new Todo
        {
            Id = _nextId++,
            Title = "Learn C#",
            Description = "Complete C# fundamentals course",
            IsCompleted = false
        });
    }

    public IEnumerable<Todo> GetAll() => _todos;

    public Todo? GetById(int id) => _todos.FirstOrDefault(t => t.Id == id);

    public Todo Create(CreateTodoRequest request)
    {
        var todo = new Todo
        {
            Id = _nextId++,
            Title = request.Title,
            Description = request.Description,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };
        _todos.Add(todo);
        return todo;
    }

    public Todo? Update(int id, UpdateTodoRequest request)
    {
        var todo = GetById(id);
        if (todo == null) return null;

        if (request.Title != null)
            todo.Title = request.Title;
        if (request.Description != null)
            todo.Description = request.Description;

        return todo;
    }

    public bool Delete(int id)
    {
        var todo = GetById(id);
        if (todo == null) return false;

        _todos.Remove(todo);
        return true;
    }

    public Todo? MarkComplete(int id)
    {
        var todo = GetById(id);
        if (todo == null) return null;

        todo.IsCompleted = true;
        todo.CompletedAt = DateTime.UtcNow;
        return todo;
    }

    public Todo? MarkIncomplete(int id)
    {
        var todo = GetById(id);
        if (todo == null) return null;

        todo.IsCompleted = false;
        todo.CompletedAt = null;
        return todo;
    }
}
