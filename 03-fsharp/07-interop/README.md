# C#/F# Interoperability

## Learning Objectives

- Call C# code from F#
- Call F# code from C#
- Understand type mapping between languages
- Learn about F# types in C#
- Master interop best practices

## Key Concepts

### Calling C# from F#

F# can directly use C# libraries and types.

```fsharp
open System.Collections.Generic
let list = List<int>()
```

### Calling F# from C#

F# modules and types are accessible from C#.

```csharp
using FSharpModule;
var result = FSharpModule.functionName();
```

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [F# Interoperability](https://docs.microsoft.com/dotnet/fsharp/language-reference/fsharp-interop)
