using TodoApi.Models;
using TodoApi.Services;
using Xunit;

namespace TodoApi.UnitTests;

public class TodoServiceTests
{
    private readonly TodoService _service;

    public TodoServiceTests()
    {
        _service = new TodoService();
    }

    [Fact]
    public void GetAll_ReturnsAllTodos()
    {
        // Act
        var todos = _service.GetAll();

        // Assert
        Assert.NotNull(todos);
        Assert.Single(todos); // seeded with one
    }

    [Fact]
    public void GetById_ExistingId_ReturnsTodo()
    {
        // Arrange
        var todos = _service.GetAll();
        var existingId = todos.First().Id;

        // Act
        var todo = _service.GetById(existingId);

        // Assert
        Assert.NotNull(todo);
        Assert.Equal(existingId, todo.Id);
    }

    [Fact]
    public void GetById_NonExistingId_ReturnsNull()
    {
        // Act
        var todo = _service.GetById(999);

        // Assert
        Assert.Null(todo);
    }

    [Fact]
    public void Create_ValidRequest_AddsTodo()
    {
        // Arrange
        var request = new CreateTodoRequest
        {
            Title = "Test Todo",
            Description = "Test Description"
        };

        // Act
        var todo = _service.Create(request);

        // Assert
        Assert.NotNull(todo);
        Assert.Equal("Test Todo", todo.Title);
        Assert.Equal("Test Description", todo.Description);
        Assert.False(todo.IsCompleted);
        Assert.True(todo.Id > 0);
    }

    [Fact]
    public void Update_ExistingId_UpdatesTodo()
    {
        // Arrange
        var todos = _service.GetAll();
        var existingId = todos.First().Id;
        var request = new UpdateTodoRequest
        {
            Title = "Updated Title",
            Description = "Updated Description"
        };

        // Act
        var updated = _service.Update(existingId, request);

        // Assert
        Assert.NotNull(updated);
        Assert.Equal("Updated Title", updated.Title);
        Assert.Equal("Updated Description", updated.Description);
    }

    [Fact]
    public void Update_NonExistingId_ReturnsNull()
    {
        // Arrange
        var request = new UpdateTodoRequest { Title = "Test" };

        // Act
        var updated = _service.Update(999, request);

        // Assert
        Assert.Null(updated);
    }

    [Fact]
    public void Delete_ExistingId_RemovesTodo()
    {
        // Arrange
        var todos = _service.GetAll();
        var existingId = todos.First().Id;

        // Act
        var deleted = _service.Delete(existingId);

        // Assert
        Assert.True(deleted);
        Assert.Null(_service.GetById(existingId));
    }

    [Fact]
    public void Delete_NonExistingId_ReturnsFalse()
    {
        // Act
        var deleted = _service.Delete(999);

        // Assert
        Assert.False(deleted);
    }

    [Fact]
    public void MarkComplete_ExistingId_MarksAsComplete()
    {
        // Arrange
        var todos = _service.GetAll();
        var existingId = todos.First().Id;

        // Act
        var completed = _service.MarkComplete(existingId);

        // Assert
        Assert.NotNull(completed);
        Assert.True(completed.IsCompleted);
        Assert.NotNull(completed.CompletedAt);
    }

    [Fact]
    public void MarkIncomplete_ExistingId_MarksAsIncomplete()
    {
        // Arrange
        var todos = _service.GetAll();
        var existingId = todos.First().Id;
        _service.MarkComplete(existingId); // first mark complete

        // Act
        var incomplete = _service.MarkIncomplete(existingId);

        // Assert
        Assert.NotNull(incomplete);
        Assert.False(incomplete.IsCompleted);
        Assert.Null(incomplete.CompletedAt);
    }
}
