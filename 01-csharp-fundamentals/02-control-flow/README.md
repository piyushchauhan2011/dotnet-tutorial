# Control Flow: Conditionals and Loops

## Learning Objectives

- Master if/else statements and switch expressions
- Understand different loop types (for, while, do-while, foreach)
- Learn about break and continue statements
- Understand pattern matching in switch expressions

## Key Concepts

### Conditionals

**if/else:**
```csharp
if (condition)
{
    // code
}
else if (anotherCondition)
{
    // code
}
else
{
    // code
}
```

**Switch Expression (C# 8.0+):**
```csharp
var result = value switch
{
    1 => "One",
    2 => "Two",
    _ => "Other"
};
```

### Loops

**for loop:**
```csharp
for (int i = 0; i < 10; i++)
{
    // code
}
```

**while loop:**
```csharp
while (condition)
{
    // code
}
```

**foreach loop:**
```csharp
foreach (var item in collection)
{
    // code
}
```

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [C# Control Flow](https://docs.microsoft.com/dotnet/csharp/language-reference/statements/selection-statements)
- [C# Iteration Statements](https://docs.microsoft.com/dotnet/csharp/language-reference/statements/iteration-statements)
