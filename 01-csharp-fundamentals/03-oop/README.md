# Object-Oriented Programming

## Learning Objectives

- Understand classes and objects
- Learn about encapsulation, inheritance, and polymorphism
- Master interfaces and abstract classes
- Understand access modifiers (public, private, protected, internal)
- Learn about properties, methods, and constructors

## Key Concepts

### Classes and Objects

```csharp
public class Person
{
    // Fields
    private string name;
    
    // Properties
    public string Name { get; set; }
    
    // Constructor
    public Person(string name)
    {
        Name = name;
    }
    
    // Method
    public void Introduce()
    {
        Console.WriteLine($"Hello, I'm {Name}");
    }
}
```

### Inheritance

```csharp
public class Student : Person
{
    public string School { get; set; }
    
    public Student(string name, string school) : base(name)
    {
        School = school;
    }
}
```

### Interfaces

```csharp
public interface IFlyable
{
    void Fly();
}

public class Bird : IFlyable
{
    public void Fly()
    {
        Console.WriteLine("Flying!");
    }
}
```

### Polymorphism

- Method overriding with `virtual` and `override`
- Method overloading
- Interface implementation

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [C# Classes](https://docs.microsoft.com/dotnet/csharp/fundamentals/object-oriented/)
- [C# Inheritance](https://docs.microsoft.com/dotnet/csharp/fundamentals/object-oriented/inheritance)
