namespace CSharpBasics.Exercises;

/// <summary>
/// Solution to Exercise 1
/// </summary>
public class Exercise1Solution
{
    public static void Run()
    {
        // 1. Declare variables
        string name = "Alice";
        int age = 25;
        double heightInMeters = 1.75;

        // 2. Calculate age in days
        int ageInDays = age * 365;

        // 3. Convert height to centimeters
        double heightInCentimeters = heightInMeters * 100;

        // 4. Print information
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Age: {age} years ({ageInDays} days)");
        Console.WriteLine($"Height: {heightInMeters}m ({heightInCentimeters}cm)");
    }
}
