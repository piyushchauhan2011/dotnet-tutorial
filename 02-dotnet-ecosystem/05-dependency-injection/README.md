# Dependency Injection

## Learning Objectives

- Understand dependency injection principles
- Learn about .NET DI container
- Master service lifetimes (Singleton, Scoped, Transient)
- Understand constructor injection
- Learn about service registration and resolution

## Key Concepts

### Service Registration

```csharp
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddSingleton<IConfigurationService, ConfigurationService>();
builder.Services.AddTransient<IEmailService, EmailService>();
```

### Service Lifetimes

- **Singleton** - One instance for the application lifetime
- **Scoped** - One instance per request/scope
- **Transient** - New instance every time

### Constructor Injection

```csharp
public class UserController
{
    private readonly IUserService _userService;
    
    public UserController(IUserService userService)
    {
        _userService = userService;
    }
}
```

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [Dependency Injection in .NET](https://docs.microsoft.com/dotnet/core/extensions/dependency-injection)
