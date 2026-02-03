# Async and Await

## Learning Objectives

- Understand asynchronous programming concepts
- Master async/await keywords
- Learn about Task and Task<T>
- Understand async best practices
- Learn about ConfigureAwait and cancellation tokens

## Key Concepts

### Async/Await

```csharp
public async Task<string> GetDataAsync()
{
    await Task.Delay(1000);
    return "Data loaded";
}
```

### Task Types

- **Task** - Represents an async operation with no return value
- **Task<T>** - Represents an async operation that returns a value
- **ValueTask<T>** - Lightweight alternative to Task<T>

### Best Practices

- Use `async Task` instead of `async void` (except event handlers)
- Use `ConfigureAwait(false)` in library code
- Handle exceptions properly
- Use cancellation tokens for long-running operations

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [Async Programming](https://docs.microsoft.com/dotnet/csharp/async)
- [Task-based Asynchronous Pattern](https://docs.microsoft.com/dotnet/standard/asynchronous-programming-patterns/task-based-asynchronous-pattern-tap)
