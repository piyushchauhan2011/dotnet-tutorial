# Console Applications

## Learning Objectives

- Create console applications in .NET
- Handle command-line arguments
- Use Console class for input/output
- Implement interactive console applications
- Learn about console formatting and colors

## Key Concepts

### Console I/O

```csharp
Console.WriteLine("Hello, World!");
string input = Console.ReadLine();
Console.Write("Enter your name: ");
```

### Command-Line Arguments

```csharp
static void Main(string[] args)
{
    foreach (string arg in args)
    {
        Console.WriteLine(arg);
    }
}
```

### Console Formatting

- Colors: `Console.ForegroundColor`, `Console.BackgroundColor`
- Cursor positioning: `Console.SetCursorPosition()`
- Clear: `Console.Clear()`

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [Console Class](https://docs.microsoft.com/dotnet/api/system.console)
