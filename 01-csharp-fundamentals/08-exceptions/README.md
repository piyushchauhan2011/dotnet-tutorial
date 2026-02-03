# Exception Handling

## Learning Objectives

- Understand exception handling with try-catch-finally
- Learn about different exception types
- Master custom exceptions
- Understand exception best practices
- Learn about using statements and resource disposal

## Key Concepts

### Try-Catch-Finally

```csharp
try
{
    // Code that might throw exception
}
catch (SpecificException ex)
{
    // Handle specific exception
}
catch (Exception ex)
{
    // Handle general exception
}
finally
{
    // Cleanup code (always executes)
}
```

### Exception Types

- **System.Exception** - Base class for all exceptions
- **ArgumentException** - Invalid argument
- **NullReferenceException** - Null reference
- **InvalidOperationException** - Invalid operation
- **Custom exceptions** - User-defined exceptions

### Best Practices

- Catch specific exceptions first
- Don't catch exceptions you can't handle
- Use finally for cleanup
- Throw meaningful exceptions
- Use using statements for IDisposable

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [Exception Handling](https://docs.microsoft.com/dotnet/csharp/fundamentals/exceptions/)
