using System;

namespace ConsoleApps.Examples;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Console Application Examples ===\n");

        DemonstrateBasicIO();
        DemonstrateCommandLineArgs(args);
        DemonstrateConsoleFormatting();
        DemonstrateInteractiveApp();
    }

    static void DemonstrateBasicIO()
    {
        Console.WriteLine("1. Basic Input/Output:");

        Console.Write("Enter your name: ");
        string? name = Console.ReadLine();
        Console.WriteLine($"Hello, {name}!");

        Console.Write("Enter your age: ");
        string? ageInput = Console.ReadLine();
        if (int.TryParse(ageInput, out int age))
        {
            Console.WriteLine($"You are {age} years old.\n");
        }
    }

    static void DemonstrateCommandLineArgs(string[] args)
    {
        Console.WriteLine("2. Command-Line Arguments:");

        if (args.Length == 0)
        {
            Console.WriteLine("  No arguments provided.");
            Console.WriteLine("  Usage: dotnet run -- arg1 arg2 arg3\n");
        }
        else
        {
            Console.WriteLine($"  Number of arguments: {args.Length}");
            for (int i = 0; i < args.Length; i++)
            {
                Console.WriteLine($"  Argument {i}: {args[i]}");
            }
            Console.WriteLine();
        }
    }

    static void DemonstrateConsoleFormatting()
    {
        Console.WriteLine("3. Console Formatting:");

        // Colors
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("  This is green text");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  This is yellow text");
        Console.ResetColor();
        Console.WriteLine("  Back to default color");

        // Background color
        Console.BackgroundColor = ConsoleColor.Blue;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("  White text on blue background");
        Console.ResetColor();
        Console.WriteLine();
    }

    static void DemonstrateInteractiveApp()
    {
        Console.WriteLine("4. Interactive Application:");

        bool running = true;
        while (running)
        {
            Console.WriteLine("  Menu:");
            Console.WriteLine("  1. Say Hello");
            Console.WriteLine("  2. Calculate Sum");
            Console.WriteLine("  3. Exit");
            Console.Write("  Choose an option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("  Hello, World!");
                    break;
                case "2":
                    Console.Write("  Enter first number: ");
                    string? num1Str = Console.ReadLine();
                    Console.Write("  Enter second number: ");
                    string? num2Str = Console.ReadLine();
                    
                    if (int.TryParse(num1Str, out int num1) && 
                        int.TryParse(num2Str, out int num2))
                    {
                        Console.WriteLine($"  Sum: {num1 + num2}");
                    }
                    else
                    {
                        Console.WriteLine("  Invalid numbers!");
                    }
                    break;
                case "3":
                    running = false;
                    Console.WriteLine("  Goodbye!");
                    break;
                default:
                    Console.WriteLine("  Invalid option!");
                    break;
            }
            Console.WriteLine();
        }
    }
}
