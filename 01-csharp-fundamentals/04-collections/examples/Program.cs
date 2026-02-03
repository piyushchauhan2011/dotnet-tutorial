using System;
using System.Collections.Generic;
using System.Linq;

namespace Collections.Examples;

public class Person
{
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public string City { get; set; } = string.Empty;
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Collections and LINQ Examples ===\n");

        DemonstrateLists();
        DemonstrateDictionaries();
        DemonstrateHashSet();
        DemonstrateLINQ();
        DemonstrateLINQMethods();
    }

    static void DemonstrateLists()
    {
        Console.WriteLine("1. Lists:");

        // List initialization
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
        Console.WriteLine($"  Initial list: {string.Join(", ", numbers)}");

        // Add elements
        numbers.Add(6);
        numbers.AddRange(new[] { 7, 8 });
        Console.WriteLine($"  After adding: {string.Join(", ", numbers)}");

        // Remove elements
        numbers.Remove(3);
        numbers.RemoveAt(0);
        Console.WriteLine($"  After removing: {string.Join(", ", numbers)}");

        // Access elements
        Console.WriteLine($"  First element: {numbers[0]}");
        Console.WriteLine($"  Count: {numbers.Count}\n");
    }

    static void DemonstrateDictionaries()
    {
        Console.WriteLine("2. Dictionaries:");

        Dictionary<string, int> ages = new Dictionary<string, int>
        {
            { "Alice", 25 },
            { "Bob", 30 },
            { "Charlie", 35 }
        };

        // Access by key
        Console.WriteLine($"  Alice's age: {ages["Alice"]}");

        // Add new entry
        ages["David"] = 28;

        // Iterate
        Console.WriteLine("  All ages:");
        foreach (var kvp in ages)
        {
            Console.WriteLine($"    {kvp.Key}: {kvp.Value}");
        }
        Console.WriteLine();
    }

    static void DemonstrateHashSet()
    {
        Console.WriteLine("3. HashSet (Unique Elements):");

        HashSet<string> uniqueNames = new HashSet<string> { "Alice", "Bob", "Alice" };
        Console.WriteLine($"  Unique names: {string.Join(", ", uniqueNames)}");
        Console.WriteLine($"  Count: {uniqueNames.Count} (Alice appears only once)\n");
    }

    static void DemonstrateLINQ()
    {
        Console.WriteLine("4. LINQ Query Syntax:");

        List<Person> people = new List<Person>
        {
            new Person { Name = "Alice", Age = 25, City = "New York" },
            new Person { Name = "Bob", Age = 30, City = "London" },
            new Person { Name = "Charlie", Age = 35, City = "New York" },
            new Person { Name = "David", Age = 28, City = "Paris" }
        };

        // Query syntax
        var adultsInNewYork = from person in people
                              where person.Age >= 25 && person.City == "New York"
                              select person.Name;

        Console.WriteLine("  Adults in New York (Query Syntax):");
        foreach (var name in adultsInNewYork)
        {
            Console.WriteLine($"    {name}");
        }
        Console.WriteLine();
    }

    static void DemonstrateLINQMethods()
    {
        Console.WriteLine("5. LINQ Method Syntax:");

        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        // Filtering
        var evens = numbers.Where(n => n % 2 == 0);
        Console.WriteLine($"  Even numbers: {string.Join(", ", evens)}");

        // Projection
        var squares = numbers.Select(n => n * n);
        Console.WriteLine($"  Squares: {string.Join(", ", squares)}");

        // Aggregation
        Console.WriteLine($"  Sum: {numbers.Sum()}");
        Console.WriteLine($"  Average: {numbers.Average()}");
        Console.WriteLine($"  Max: {numbers.Max()}");
        Console.WriteLine($"  Min: {numbers.Min()}");

        // Ordering
        var descending = numbers.OrderByDescending(n => n);
        Console.WriteLine($"  Descending: {string.Join(", ", descending)}");

        // First/Last
        Console.WriteLine($"  First: {numbers.First()}");
        Console.WriteLine($"  Last: {numbers.Last()}");

        // Any/All
        Console.WriteLine($"  Any > 5: {numbers.Any(n => n > 5)}");
        Console.WriteLine($"  All > 0: {numbers.All(n => n > 0)}");

        // Grouping
        var grouped = numbers.GroupBy(n => n % 2 == 0 ? "Even" : "Odd");
        Console.WriteLine("  Grouped by Even/Odd:");
        foreach (var group in grouped)
        {
            Console.WriteLine($"    {group.Key}: {string.Join(", ", group)}");
        }
    }
}
