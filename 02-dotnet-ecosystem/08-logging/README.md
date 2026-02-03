# Logging in .NET

## Learning Objectives

- Understand logging abstractions (ILogger, ILoggerFactory)
- Learn about log levels (Trace, Debug, Information, Warning, Error, Critical)
- Master structured logging
- Understand logging providers (Console, File, Application Insights)
- Learn about logging best practices

## Key Concepts

### ILogger

```csharp
public class MyService
{
    private readonly ILogger<MyService> _logger;
    
    public MyService(ILogger<MyService> logger)
    {
        _logger = logger;
    }
    
    public void DoWork()
    {
        _logger.LogInformation("Doing work");
    }
}
```

### Log Levels

- Trace - Very detailed
- Debug - Debugging information
- Information - General information
- Warning - Warning messages
- Error - Error messages
- Critical - Critical failures

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [Logging in .NET](https://docs.microsoft.com/dotnet/core/extensions/logging)
