# F# Basics

## Learning Objectives

- Understand F# syntax and indentation
- Learn about F# types (int, string, float, etc.)
- Master let bindings and immutability
- Understand modules and namespaces
- Learn about type inference

## Key Concepts

### Let Bindings

```fsharp
let x = 10
let name = "Alice"
let pi = 3.14159
```

### Immutability

By default, values in F# are immutable.

```fsharp
let x = 5
// x <- 10  // Error! Cannot reassign
```

### Type Inference

F# infers types automatically:

```fsharp
let add x y = x + y  // int -> int -> int
```

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [F# Language Reference](https://docs.microsoft.com/dotnet/fsharp/language-reference/)
