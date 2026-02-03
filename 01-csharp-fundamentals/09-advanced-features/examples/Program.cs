using System;

namespace AdvancedFeatures.Examples;

// Records - value-based equality
public record Person(string Name, int Age);

public record Employee(string Name, int Age, string Department) : Person(Name, Age);

// Class with init-only properties
public class Product
{
    public string Name { get; init; } = string.Empty;
    public decimal Price { get; init; }
}

// Class with required members
public class Order
{
    public required int Id { get; set; }
    public required string CustomerName { get; set; } = string.Empty;
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Advanced C# Features Examples ===\n");

        DemonstrateRecords();
        DemonstratePatternMatching();
        DemonstrateNullableReferenceTypes();
        DemonstrateInitOnlyProperties();
        DemonstrateExpressionBodiedMembers();
    }

    static void DemonstrateRecords()
    {
        Console.WriteLine("1. Records:");

        Person person1 = new Person("Alice", 25);
        Person person2 = new Person("Alice", 25);
        Person person3 = new Person("Bob", 30);

        // Value-based equality
        Console.WriteLine($"  person1 == person2: {person1 == person2}"); // true
        Console.WriteLine($"  person1 == person3: {person1 == person3}"); // false

        // With expression (creates new record with modified values)
        Person olderPerson = person1 with { Age = 26 };
        Console.WriteLine($"  Original age: {person1.Age}");
        Console.WriteLine($"  New age: {olderPerson.Age}");

        // Record inheritance
        Employee employee = new Employee("Charlie", 35, "IT");
        Console.WriteLine($"  Employee: {employee.Name}, Age: {employee.Age}, Dept: {employee.Department}\n");
    }

    static void DemonstratePatternMatching()
    {
        Console.WriteLine("2. Pattern Matching:");

        // Switch expression with patterns
        object value = 42;
        string description = value switch
        {
            int i when i > 0 => $"Positive integer: {i}",
            int i when i < 0 => $"Negative integer: {i}",
            int => "Zero",
            string s => $"String: {s}",
            null => "Null",
            _ => "Unknown type"
        };
        Console.WriteLine($"  Pattern match result: {description}");

        // Is pattern
        if (value is int number && number > 0)
        {
            Console.WriteLine($"  Is positive integer: {number}");
        }

        // Type pattern
        if (value is string text)
        {
            Console.WriteLine($"  Is string: {text}");
        }
        else if (value is int num)
        {
            Console.WriteLine($"  Is integer: {num}\n");
        }
    }

    static void DemonstrateNullableReferenceTypes()
    {
        Console.WriteLine("3. Nullable Reference Types:");

        string? nullableString = null; // Can be null
        string nonNullableString = "Hello"; // Cannot be null

        // Null-coalescing operator
        string result = nullableString ?? "Default";
        Console.WriteLine($"  Nullable string result: {result}");

        // Null-conditional operator
        int? length = nullableString?.Length;
        Console.WriteLine($"  Length of nullable string: {length}");

        // Null-forgiving operator (use carefully!)
        string forced = nullableString!; // Suppresses warning
        Console.WriteLine($"  Forced non-null: {forced ?? "null"}\n");
    }

    static void DemonstrateInitOnlyProperties()
    {
        Console.WriteLine("4. Init-Only Properties:");

        // Can only be set during initialization
        Product product = new Product
        {
            Name = "Laptop",
            Price = 999.99m
        };

        Console.WriteLine($"  Product: {product.Name}, Price: ${product.Price}");

        // Required members
        Order order = new Order
        {
            Id = 1,
            CustomerName = "John Doe"
        };
        Console.WriteLine($"  Order ID: {order.Id}, Customer: {order.CustomerName}\n");
    }

    static void DemonstrateExpressionBodiedMembers()
    {
        Console.WriteLine("5. Expression-Bodied Members:");

        Calculator calc = new Calculator();
        Console.WriteLine($"  Add(5, 3) = {calc.Add(5, 3)}");
        Console.WriteLine($"  Multiply(4, 7) = {calc.Multiply(4, 7)}");
        Console.WriteLine($"  FullName = {calc.FullName}");
    }
}

// Expression-bodied members
public class Calculator
{
    private string firstName = "John";
    private string lastName = "Doe";

    // Expression-bodied method
    public int Add(int a, int b) => a + b;

    // Expression-bodied property
    public string FullName => $"{firstName} {lastName}";

    // Traditional method for comparison
    public int Multiply(int a, int b)
    {
        return a * b;
    }
}
