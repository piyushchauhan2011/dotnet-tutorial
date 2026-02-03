using System;

namespace Exceptions.Examples;

// Custom exception
public class InvalidAgeException : Exception
{
    public InvalidAgeException(string message) : base(message)
    {
    }

    public InvalidAgeException(string message, Exception innerException) 
        : base(message, innerException)
    {
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Exception Handling Examples ===\n");

        DemonstrateBasicExceptionHandling();
        DemonstrateMultipleCatchBlocks();
        DemonstrateFinallyBlock();
        DemonstrateCustomException();
        DemonstrateUsingStatement();
    }

    static void DemonstrateBasicExceptionHandling()
    {
        Console.WriteLine("1. Basic Exception Handling:");

        try
        {
            int result = Divide(10, 0);
            Console.WriteLine($"  Result: {result}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"  Error: {ex.Message}");
        }
        Console.WriteLine();
    }

    static int Divide(int a, int b)
    {
        if (b == 0)
            throw new DivideByZeroException("Cannot divide by zero");
        return a / b;
    }

    static void DemonstrateMultipleCatchBlocks()
    {
        Console.WriteLine("2. Multiple Catch Blocks:");

        try
        {
            ProcessNumber(-5);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"  ArgumentException: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  General Exception: {ex.Message}");
        }
        Console.WriteLine();
    }

    static void ProcessNumber(int number)
    {
        if (number < 0)
            throw new ArgumentException("Number must be non-negative", nameof(number));
        
        Console.WriteLine($"  Processing number: {number}");
    }

    static void DemonstrateFinallyBlock()
    {
        Console.WriteLine("3. Finally Block:");

        try
        {
            Console.WriteLine("  In try block");
            throw new Exception("Something went wrong");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  In catch block: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("  In finally block (always executes)");
        }
        Console.WriteLine();
    }

    static void DemonstrateCustomException()
    {
        Console.WriteLine("4. Custom Exception:");

        try
        {
            SetAge(-5);
        }
        catch (InvalidAgeException ex)
        {
            Console.WriteLine($"  Custom Exception: {ex.Message}");
        }
        Console.WriteLine();
    }

    static void SetAge(int age)
    {
        if (age < 0)
            throw new InvalidAgeException($"Age cannot be negative: {age}");
        
        Console.WriteLine($"  Age set to: {age}");
    }

    static void DemonstrateUsingStatement()
    {
        Console.WriteLine("5. Using Statement (Automatic Disposal):");

        // Using statement ensures Dispose() is called
        using (var resource = new DisposableResource())
        {
            resource.DoSomething();
        } // Dispose() is automatically called here

        Console.WriteLine("  Resource disposed\n");
    }
}

// Example of IDisposable
public class DisposableResource : IDisposable
{
    public void DoSomething()
    {
        Console.WriteLine("  Using resource...");
    }

    public void Dispose()
    {
        Console.WriteLine("  Disposing resource...");
    }
}
