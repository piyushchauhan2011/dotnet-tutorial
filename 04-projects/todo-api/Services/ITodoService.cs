using TodoApi.Models;

namespace TodoApi.Services;

public interface ITodoService
{
    IEnumerable<Todo> GetAll();
    Todo? GetById(int id);
    Todo Create(CreateTodoRequest request);
    Todo? Update(int id, UpdateTodoRequest request);
    bool Delete(int id);
    Todo? MarkComplete(int id);
    Todo? MarkIncomplete(int id);
}
