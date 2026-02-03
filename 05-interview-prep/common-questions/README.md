# Common Interview Questions

## C# Language Questions

### 1. What is the difference between value types and reference types?

**Answer:**
- **Value types** store data directly (int, bool, struct). They are stored on the stack.
- **Reference types** store references to data (class, string, array). They are stored on the heap.

### 2. Explain the difference between `==` and `Equals()`.

**Answer:**
- `==` is an operator that can be overloaded. For reference types, it compares references by default.
- `Equals()` is a virtual method that compares values. Can be overridden for custom equality logic.

### 3. What is the difference between `string` and `StringBuilder`?

**Answer:**
- `string` is immutable - each operation creates a new string object.
- `StringBuilder` is mutable - allows efficient string manipulation without creating new objects.

### 4. Explain async/await.

**Answer:**
- `async` marks a method as asynchronous
- `await` pauses execution until the awaited task completes
- Allows non-blocking I/O operations
- Returns `Task` or `Task<T>`

### 5. What are generics and why use them?

**Answer:**
- Generics allow type-safe code reuse
- Provide compile-time type checking
- Avoid boxing/unboxing for value types
- Example: `List<T>`, `Dictionary<TKey, TValue>`

## .NET Framework Questions

### 1. What is the difference between .NET Framework, .NET Core, and .NET?

**Answer:**
- **.NET Framework** - Windows-only, older version
- **.NET Core** - Cross-platform, open-source (predecessor to .NET 5+)
- **.NET** - Unified platform (.NET 5+), cross-platform, modern

### 2. Explain the .NET garbage collection.

**Answer:**
- Automatic memory management
- Generational GC (Gen 0, 1, 2)
- Collects objects that are no longer referenced
- Non-deterministic - runs when needed

### 3. What is Dependency Injection?

**Answer:**
- Design pattern for Inversion of Control
- Dependencies are injected rather than created
- Improves testability and maintainability
- Built into ASP.NET Core

### 4. Explain the difference between `IEnumerable`, `ICollection`, and `IList`.

**Answer:**
- `IEnumerable` - Basic iteration, read-only
- `ICollection` - Adds Count, Add, Remove, Clear
- `IList` - Adds index-based access

### 5. What is Entity Framework Core?

**Answer:**
- ORM (Object-Relational Mapping) framework
- Maps database tables to C# classes
- Provides LINQ queries that translate to SQL
- Supports migrations and change tracking

## ASP.NET Core Questions

### 1. Explain the request pipeline in ASP.NET Core.

**Answer:**
- Middleware components process requests in order
- Each middleware can modify request/response
- Examples: Authentication, Routing, CORS, Static Files

### 2. What is the difference between `AddSingleton`, `AddScoped`, and `AddTransient`?

**Answer:**
- **Singleton** - One instance for application lifetime
- **Scoped** - One instance per HTTP request
- **Transient** - New instance every time

### 3. Explain Model Binding in ASP.NET Core.

**Answer:**
- Automatically maps HTTP request data to action parameters
- Supports query strings, form data, route data, headers
- Uses `[FromBody]`, `[FromQuery]`, `[FromRoute]` attributes

### 4. What is Middleware?

**Answer:**
- Components that handle requests and responses
- Executed in sequence
- Can short-circuit the pipeline
- Examples: Authentication, Logging, Error Handling

## Design Patterns

### 1. Explain SOLID principles.

**Answer:**
- **S**ingle Responsibility - One class, one reason to change
- **O**pen/Closed - Open for extension, closed for modification
- **L**iskov Substitution - Derived classes must be substitutable
- **I**nterface Segregation - Many specific interfaces
- **D**ependency Inversion - Depend on abstractions

### 2. What is the Repository Pattern?

**Answer:**
- Abstracts data access logic
- Separates business logic from data access
- Makes code testable and maintainable

## Further Reading

- [C# Interview Questions](https://docs.microsoft.com/dotnet/csharp/)
- [.NET Interview Guide](https://docs.microsoft.com/dotnet/)
