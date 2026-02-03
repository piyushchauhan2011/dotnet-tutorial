# ASP.NET Core Web Applications

## Learning Objectives

- Build web applications with ASP.NET Core MVC
- Understand Razor views and layouts
- Learn about model-view-controller pattern
- Master form handling and validation
- Understand Blazor for interactive web UIs
- Learn about view components and partial views

## Key Concepts

### MVC Pattern

- **Model** - Data and business logic
- **View** - User interface (Razor)
- **Controller** - Handles requests and coordinates

### Razor Syntax

```razor
@model Product
<h1>@Model.Name</h1>
@if (Model.Price > 100)
{
    <p>Expensive!</p>
}
```

### Blazor

Blazor allows building interactive web UIs with C# instead of JavaScript.

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [ASP.NET Core MVC](https://docs.microsoft.com/aspnet/core/mvc/)
- [Blazor](https://docs.microsoft.com/aspnet/core/blazor/)
