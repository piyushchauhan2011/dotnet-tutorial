using System;

namespace ControlFlow.Examples;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Control Flow Examples ===\n");

        DemonstrateIfElse();
        DemonstrateSwitch();
        DemonstrateForLoop();
        DemonstrateWhileLoop();
        DemonstrateForeachLoop();
        DemonstrateBreakContinue();
    }

    static void DemonstrateIfElse()
    {
        Console.WriteLine("1. If/Else Statements:");

        int score = 85;

        if (score >= 90)
        {
            Console.WriteLine($"  Score {score}: Grade A");
        }
        else if (score >= 80)
        {
            Console.WriteLine($"  Score {score}: Grade B");
        }
        else if (score >= 70)
        {
            Console.WriteLine($"  Score {score}: Grade C");
        }
        else
        {
            Console.WriteLine($"  Score {score}: Grade F");
        }

        // Ternary operator
        string status = score >= 60 ? "Pass" : "Fail";
        Console.WriteLine($"  Status: {status}\n");
    }

    static void DemonstrateSwitch()
    {
        Console.WriteLine("2. Switch Statements:");

        int dayOfWeek = 3;

        // Traditional switch
        switch (dayOfWeek)
        {
            case 1:
                Console.WriteLine("  Monday");
                break;
            case 2:
                Console.WriteLine("  Tuesday");
                break;
            case 3:
                Console.WriteLine("  Wednesday");
                break;
            default:
                Console.WriteLine("  Other day");
                break;
        }

        // Switch expression (C# 8.0+)
        string dayName = dayOfWeek switch
        {
            1 => "Monday",
            2 => "Tuesday",
            3 => "Wednesday",
            4 => "Thursday",
            5 => "Friday",
            6 => "Saturday",
            7 => "Sunday",
            _ => "Invalid"
        };
        Console.WriteLine($"  Day name: {dayName}\n");
    }

    static void DemonstrateForLoop()
    {
        Console.WriteLine("3. For Loop:");

        Console.Write("  Counting 1 to 5: ");
        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"{i} ");
        }
        Console.WriteLine();

        // Nested loops
        Console.WriteLine("  Multiplication table (2x2):");
        for (int i = 1; i <= 2; i++)
        {
            for (int j = 1; j <= 2; j++)
            {
                Console.WriteLine($"    {i} x {j} = {i * j}");
            }
        }
        Console.WriteLine();
    }

    static void DemonstrateWhileLoop()
    {
        Console.WriteLine("4. While Loop:");

        int count = 0;
        Console.Write("  Counting with while: ");
        while (count < 5)
        {
            Console.Write($"{count} ");
            count++;
        }
        Console.WriteLine();

        // Do-while loop (executes at least once)
        int number = 0;
        Console.Write("  Do-while example: ");
        do
        {
            Console.Write($"{number} ");
            number++;
        } while (number < 3);
        Console.WriteLine("\n");
    }

    static void DemonstrateForeachLoop()
    {
        Console.WriteLine("5. Foreach Loop:");

        int[] numbers = { 10, 20, 30, 40, 50 };
        Console.Write("  Array elements: ");
        foreach (int num in numbers)
        {
            Console.Write($"{num} ");
        }
        Console.WriteLine();

        string[] fruits = { "Apple", "Banana", "Cherry" };
        Console.Write("  Fruits: ");
        foreach (var fruit in fruits)
        {
            Console.Write($"{fruit} ");
        }
        Console.WriteLine("\n");
    }

    static void DemonstrateBreakContinue()
    {
        Console.WriteLine("6. Break and Continue:");

        Console.Write("  Break example (stop at 3): ");
        for (int i = 1; i <= 5; i++)
        {
            if (i == 3)
                break;
            Console.Write($"{i} ");
        }
        Console.WriteLine();

        Console.Write("  Continue example (skip 3): ");
        for (int i = 1; i <= 5; i++)
        {
            if (i == 3)
                continue;
            Console.Write($"{i} ");
        }
        Console.WriteLine();
    }
}
