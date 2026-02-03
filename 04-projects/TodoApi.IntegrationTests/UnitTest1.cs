using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using TodoApi.Models;

namespace TodoApi.IntegrationTests;

public class TodosApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public TodosApiTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_ReturnsSuccessAndTodos()
    {
        // Act
        var response = await _client.GetAsync("/api/todos");

        // Assert
        response.EnsureSuccessStatusCode();
        var todos = await response.Content.ReadFromJsonAsync<IEnumerable<Todo>>();
        Assert.NotNull(todos);
        Assert.NotEmpty(todos);
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsTodo()
    {
        // Arrange
        var createResponse = await _client.PostAsJsonAsync("/api/todos", new CreateTodoRequest
        {
            Title = "Integration Test Todo",
            Description = "Test Description"
        });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<Todo>();
        Assert.NotNull(created);

        // Act
        var response = await _client.GetAsync($"/api/todos/{created.Id}");

        // Assert
        response.EnsureSuccessStatusCode();
        var todo = await response.Content.ReadFromJsonAsync<Todo>();
        Assert.NotNull(todo);
        Assert.Equal(created.Id, todo.Id);
        Assert.Equal("Integration Test Todo", todo.Title);
    }

    [Fact]
    public async Task GetById_NonExistingId_ReturnsNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/todos/999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_ValidRequest_ReturnsCreatedTodo()
    {
        // Arrange
        var request = new CreateTodoRequest
        {
            Title = "New Todo",
            Description = "New Description"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/todos", request);

        // Assert
        response.EnsureSuccessStatusCode();
        var todo = await response.Content.ReadFromJsonAsync<Todo>();
        Assert.NotNull(todo);
        Assert.Equal("New Todo", todo.Title);
        Assert.Equal("New Description", todo.Description);
        Assert.False(todo.IsCompleted);
    }

    [Fact]
    public async Task Create_InvalidRequest_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateTodoRequest
        {
            Title = "", // invalid
            Description = "Test"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/todos", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_ExistingId_ReturnsUpdatedTodo()
    {
        // Arrange
        var createResponse = await _client.PostAsJsonAsync("/api/todos", new CreateTodoRequest
        {
            Title = "Original",
            Description = "Original Desc"
        });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<Todo>();
        Assert.NotNull(created);

        var updateRequest = new UpdateTodoRequest
        {
            Title = "Updated Title",
            Description = "Updated Description"
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/todos/{created.Id}", updateRequest);

        // Assert
        response.EnsureSuccessStatusCode();
        var updated = await response.Content.ReadFromJsonAsync<Todo>();
        Assert.NotNull(updated);
        Assert.Equal("Updated Title", updated.Title);
        Assert.Equal("Updated Description", updated.Description);
    }

    [Fact]
    public async Task Delete_ExistingId_ReturnsNoContent()
    {
        // Arrange
        var createResponse = await _client.PostAsJsonAsync("/api/todos", new CreateTodoRequest
        {
            Title = "To Delete",
            Description = "Will be deleted"
        });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<Todo>();
        Assert.NotNull(created);

        // Act
        var response = await _client.DeleteAsync($"/api/todos/{created.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Verify deleted
        var getResponse = await _client.GetAsync($"/api/todos/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task MarkComplete_ExistingId_ReturnsCompletedTodo()
    {
        // Arrange
        var createResponse = await _client.PostAsJsonAsync("/api/todos", new CreateTodoRequest
        {
            Title = "To Complete",
            Description = "Will be completed"
        });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<Todo>();
        Assert.NotNull(created);

        // Act
        var response = await _client.PatchAsync($"/api/todos/{created.Id}/complete", null);

        // Assert
        response.EnsureSuccessStatusCode();
        var completed = await response.Content.ReadFromJsonAsync<Todo>();
        Assert.NotNull(completed);
        Assert.True(completed.IsCompleted);
        Assert.NotNull(completed.CompletedAt);
    }
}
