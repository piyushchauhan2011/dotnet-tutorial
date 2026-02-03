# Configuration in .NET

## Learning Objectives

- Understand configuration sources (appsettings.json, environment variables)
- Learn about IConfiguration interface
- Master configuration binding
- Understand user secrets for development
- Learn about configuration providers

## Key Concepts

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=..."
  },
  "Logging": {
    "LogLevel": "Default": "Information"
  }
}
```

### Configuration Binding

```csharp
var settings = new AppSettings();
configuration.Bind(settings);
```

### User Secrets

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "value"
```

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [Configuration in .NET](https://docs.microsoft.com/dotnet/core/extensions/configuration)
