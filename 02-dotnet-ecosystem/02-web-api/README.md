# ASP.NET Core Web API

## Learning Objectives

- Create RESTful APIs with ASP.NET Core
- Understand controllers and routing
- Learn about HTTP verbs (GET, POST, PUT, DELETE)
- Master model binding and validation
- Understand middleware and request pipeline
- Learn about API versioning and documentation

## Key Concepts

### Controllers

```csharp
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(products);
    }
}
```

### HTTP Verbs

- GET - Retrieve resources
- POST - Create resources
- PUT - Update resources
- DELETE - Delete resources

### Model Binding

```csharp
[HttpPost]
public IActionResult Create([FromBody] Product product)
{
    // Model binding automatically maps JSON to Product
}
```

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [ASP.NET Core Web API](https://docs.microsoft.com/aspnet/core/web-api/)
