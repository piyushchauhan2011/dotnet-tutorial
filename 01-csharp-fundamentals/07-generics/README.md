# Generics

## Learning Objectives

- Understand generic types and methods
- Learn about generic constraints
- Master generic collections
- Understand covariance and contravariance
- Learn when and how to use generics

## Key Concepts

### Generic Classes

```csharp
public class Repository<T>
{
    private List<T> items = new List<T>();
    
    public void Add(T item)
    {
        items.Add(item);
    }
    
    public T Get(int index)
    {
        return items[index];
    }
}
```

### Generic Methods

```csharp
public static T Max<T>(T a, T b) where T : IComparable<T>
{
    return a.CompareTo(b) > 0 ? a : b;
}
```

### Constraints

- `where T : struct` - Value type
- `where T : class` - Reference type
- `where T : new()` - Has parameterless constructor
- `where T : BaseClass` - Inherits from BaseClass
- `where T : IInterface` - Implements IInterface

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [C# Generics](https://docs.microsoft.com/dotnet/csharp/fundamentals/types/generics)
