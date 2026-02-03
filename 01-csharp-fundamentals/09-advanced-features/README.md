# Advanced C# Features

## Learning Objectives

- Understand records and value equality
- Master pattern matching (switch expressions, is patterns)
- Learn about nullable reference types
- Understand init-only properties and required members
- Learn about file-scoped namespaces and global usings
- Master expression-bodied members

## Key Concepts

### Records

Records provide value-based equality and immutability.

```csharp
public record Person(string Name, int Age);

// Usage
var person1 = new Person("Alice", 25);
var person2 = new Person("Alice", 25);
bool equal = person1 == person2; // true
```

### Pattern Matching

```csharp
var result = obj switch
{
    int i when i > 0 => "Positive",
    int i when i < 0 => "Negative",
    int => "Zero",
    string s => $"String: {s}",
    _ => "Unknown"
};
```

### Nullable Reference Types

```csharp
string? nullableString = null; // Can be null
string nonNullableString = "Hello"; // Cannot be null
```

### Init-Only Properties

```csharp
public class Person
{
    public string Name { get; init; }
}
```

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [C# Records](https://docs.microsoft.com/dotnet/csharp/language-reference/builtin-types/record)
- [Pattern Matching](https://docs.microsoft.com/dotnet/csharp/pattern-matching)
- [Nullable Reference Types](https://docs.microsoft.com/dotnet/csharp/nullable-references)
