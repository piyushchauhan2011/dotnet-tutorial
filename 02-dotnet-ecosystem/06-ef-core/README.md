# Entity Framework Core

## Learning Objectives

- Understand ORM (Object-Relational Mapping) concepts
- Create database models and DbContext
- Master migrations and database updates
- Learn about LINQ queries with EF Core
- Understand relationships (one-to-many, many-to-many)
- Learn about change tracking and saving

## Key Concepts

### DbContext

```csharp
public class AppDbContext : DbContext
{
    public DbSet<Product> Products { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite("Data Source=app.db");
    }
}
```

### Migrations

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### LINQ Queries

```csharp
var products = context.Products
    .Where(p => p.Price > 100)
    .ToList();
```

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
