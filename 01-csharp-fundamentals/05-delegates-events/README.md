# Delegates, Events, and Lambdas

## Learning Objectives

- Understand delegates and their use cases
- Learn about events and event handlers
- Master lambda expressions and anonymous methods
- Understand Func and Action delegates
- Learn about expression trees

## Key Concepts

### Delegates

Delegates are type-safe function pointers that can reference methods.

```csharp
public delegate int MathOperation(int a, int b);

MathOperation add = (a, b) => a + b;
int result = add(5, 3); // 8
```

### Built-in Delegates

**Action<T>** - No return value
**Func<T, TResult>** - Returns a value
**Predicate<T>** - Returns bool

### Events

Events are a way for classes to notify other classes when something happens.

```csharp
public event EventHandler SomethingHappened;

protected virtual void OnSomethingHappened()
{
    SomethingHappened?.Invoke(this, EventArgs.Empty);
}
```

### Lambda Expressions

```csharp
// Lambda expression
Func<int, int> square = x => x * x;

// Lambda with multiple parameters
Func<int, int, int> add = (x, y) => x + y;
```

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [C# Delegates](https://docs.microsoft.com/dotnet/csharp/programming-guide/delegates/)
- [C# Events](https://docs.microsoft.com/dotnet/csharp/events-overview)
