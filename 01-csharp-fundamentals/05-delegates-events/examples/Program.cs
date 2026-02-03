using System;

namespace DelegatesEvents.Examples;

// Custom delegate
public delegate int MathOperation(int a, int b);

// Event publisher
public class Button
{
    public event EventHandler? Clicked;

    public void Click()
    {
        Console.WriteLine("Button clicked!");
        OnClicked();
    }

    protected virtual void OnClicked()
    {
        Clicked?.Invoke(this, EventArgs.Empty);
    }
}

// Event subscriber
public class Logger
{
    public void LogButtonClick(object? sender, EventArgs e)
    {
        Console.WriteLine("Logger: Button was clicked!");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Delegates, Events, and Lambdas Examples ===\n");

        DemonstrateDelegates();
        DemonstrateBuiltInDelegates();
        DemonstrateEvents();
        DemonstrateLambdas();
    }

    static void DemonstrateDelegates()
    {
        Console.WriteLine("1. Custom Delegates:");

        // Create delegate instances
        MathOperation add = Add;
        MathOperation multiply = Multiply;

        // Use delegates
        int sum = add(5, 3);
        int product = multiply(5, 3);

        Console.WriteLine($"  Add(5, 3) = {sum}");
        Console.WriteLine($"  Multiply(5, 3) = {product}");

        // Multicast delegate
        MathOperation combined = add + multiply;
        int result = combined(5, 3); // Returns result of last method
        Console.WriteLine($"  Combined delegate result: {result}\n");
    }

    static int Add(int a, int b) => a + b;
    static int Multiply(int a, int b) => a * b;

    static void DemonstrateBuiltInDelegates()
    {
        Console.WriteLine("2. Built-in Delegates (Func, Action, Predicate):");

        // Func<T, TResult> - returns a value
        Func<int, int> square = x => x * x;
        Func<int, int, int> add = (x, y) => x + y;
        Console.WriteLine($"  Square(5) = {square(5)}");
        Console.WriteLine($"  Add(3, 4) = {add(3, 4)}");

        // Action<T> - no return value
        Action<string> greet = name => Console.WriteLine($"  Hello, {name}!");
        greet("Alice");

        // Predicate<T> - returns bool
        Predicate<int> isEven = x => x % 2 == 0;
        Console.WriteLine($"  Is 4 even? {isEven(4)}");
        Console.WriteLine($"  Is 5 even? {isEven(5)}\n");
    }

    static void DemonstrateEvents()
    {
        Console.WriteLine("3. Events:");

        Button button = new Button();
        Logger logger = new Logger();

        // Subscribe to event
        button.Clicked += logger.LogButtonClick;
        button.Clicked += (sender, e) => Console.WriteLine("  Anonymous handler: Button clicked!");

        // Trigger event
        button.Click();

        // Unsubscribe
        button.Clicked -= logger.LogButtonClick;
        Console.WriteLine("  After unsubscribing logger:");
        button.Click();
        Console.WriteLine();
    }

    static void DemonstrateLambdas()
    {
        Console.WriteLine("4. Lambda Expressions:");

        // Simple lambda
        Func<int, int> doubleValue = x => x * 2;
        Console.WriteLine($"  Double 5: {doubleValue(5)}");

        // Lambda with multiple parameters
        Func<int, int, int> power = (baseNum, exponent) =>
        {
            int result = 1;
            for (int i = 0; i < exponent; i++)
            {
                result *= baseNum;
            }
            return result;
        };
        Console.WriteLine($"  2^3 = {power(2, 3)}");

        // Lambda in LINQ
        int[] numbers = { 1, 2, 3, 4, 5 };
        var evens = numbers.Where(n => n % 2 == 0);
        Console.WriteLine($"  Even numbers: {string.Join(", ", evens)}");

        // Lambda with no parameters
        Action sayHello = () => Console.WriteLine("  Hello from lambda!");
        sayHello();
    }
}
