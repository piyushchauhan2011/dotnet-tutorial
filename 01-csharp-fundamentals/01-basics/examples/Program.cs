using System;

namespace CSharpBasics.Examples;

/// <summary>
/// Demonstrates basic C# concepts: variables, types, and operators
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== C# Basics Examples ===\n");

        // 1. Variable Declarations
        DemonstrateVariables();

        // 2. Type Conversion
        DemonstrateTypeConversion();

        // 3. Operators
        DemonstrateOperators();

        // 4. Nullable Types
        DemonstrateNullableTypes();

        // 5. String Operations
        DemonstrateStrings();
    }

    static void DemonstrateVariables()
    {
        Console.WriteLine("1. Variable Declarations:");
        
        // Value types
        int age = 25;
        double height = 5.9;
        bool isStudent = true;
        char grade = 'A';

        // Reference types
        string name = "Alice";
        object obj = new object();

        // Implicit typing
        var count = 10; // Compiler infers int
        var message = "Hello"; // Compiler infers string

        Console.WriteLine($"  Age: {age}, Height: {height}, IsStudent: {isStudent}");
        Console.WriteLine($"  Grade: {grade}, Name: {name}");
        Console.WriteLine($"  Count: {count}, Message: {message}\n");
    }

    static void DemonstrateTypeConversion()
    {
        Console.WriteLine("2. Type Conversion:");

        // Implicit conversion (safe, no data loss)
        int smallNumber = 100;
        long largeNumber = smallNumber;
        Console.WriteLine($"  Implicit: int {smallNumber} -> long {largeNumber}");

        // Explicit conversion (cast)
        double pi = 3.14159;
        int intPi = (int)pi;
        Console.WriteLine($"  Explicit cast: double {pi} -> int {intPi}");

        // Using Convert class
        string numberString = "42";
        int convertedNumber = Convert.ToInt32(numberString);
        Console.WriteLine($"  Convert: string \"{numberString}\" -> int {convertedNumber}");

        // Parse methods
        int parsedNumber = int.Parse("123");
        bool success = int.TryParse("456", out int result);
        Console.WriteLine($"  Parse: {parsedNumber}, TryParse: {result} (success: {success})\n");
    }

    static void DemonstrateOperators()
    {
        Console.WriteLine("3. Operators:");

        int a = 10, b = 3;

        // Arithmetic operators
        Console.WriteLine($"  Arithmetic: {a} + {b} = {a + b}");
        Console.WriteLine($"  Arithmetic: {a} - {b} = {a - b}");
        Console.WriteLine($"  Arithmetic: {a} * {b} = {a * b}");
        Console.WriteLine($"  Arithmetic: {a} / {b} = {a / b}");
        Console.WriteLine($"  Arithmetic: {a} % {b} = {a % b}");

        // Comparison operators
        Console.WriteLine($"  Comparison: {a} == {b} = {a == b}");
        Console.WriteLine($"  Comparison: {a} > {b} = {a > b}");

        // Logical operators
        bool x = true, y = false;
        Console.WriteLine($"  Logical: {x} && {y} = {x && y}");
        Console.WriteLine($"  Logical: {x} || {y} = {x || y}");
        Console.WriteLine($"  Logical: !{x} = {!x}");

        // Assignment operators
        int c = 5;
        c += 3; // c = c + 3
        Console.WriteLine($"  Assignment: c += 3 results in {c}\n");
    }

    static void DemonstrateNullableTypes()
    {
        Console.WriteLine("4. Nullable Types:");

        // Nullable value types
        int? nullableInt = null;
        int? nullableIntWithValue = 42;

        Console.WriteLine($"  Nullable int (null): {nullableInt}");
        Console.WriteLine($"  Nullable int (value): {nullableIntWithValue}");

        // Null-coalescing operator
        int result = nullableInt ?? 0;
        Console.WriteLine($"  Null-coalescing: null ?? 0 = {result}");

        // Null-conditional operator
        string? nullableString = null;
        int length = nullableString?.Length ?? 0;
        Console.WriteLine($"  Null-conditional: null?.Length ?? 0 = {length}\n");
    }

    static void DemonstrateStrings()
    {
        Console.WriteLine("5. String Operations:");

        string firstName = "John";
        string lastName = "Doe";

        // String concatenation
        string fullName = firstName + " " + lastName;
        Console.WriteLine($"  Concatenation: {fullName}");

        // String interpolation
        string greeting = $"Hello, {firstName}!";
        Console.WriteLine($"  Interpolation: {greeting}");

        // String methods
        string text = "  Hello World  ";
        Console.WriteLine($"  Original: '{text}'");
        Console.WriteLine($"  Trimmed: '{text.Trim()}'");
        Console.WriteLine($"  Upper: '{text.ToUpper()}'");
        Console.WriteLine($"  Lower: '{text.ToLower()}'");
        Console.WriteLine($"  Length: {text.Length}");
        Console.WriteLine($"  Contains 'World': {text.Contains("World")}");
    }
}
