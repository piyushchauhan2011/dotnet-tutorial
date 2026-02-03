# Functional Programming in F#

## Learning Objectives

- Understand pure functions
- Master function composition
- Learn about higher-order functions
- Understand currying and partial application
- Learn about immutability and data structures

## Key Concepts

### Pure Functions

Functions that always return the same output for the same input.

```fsharp
let square x = x * x  // Pure function
```

### Function Composition

```fsharp
let addOne x = x + 1
let multiplyByTwo x = x * 2
let composed = addOne >> multiplyByTwo
```

### Higher-Order Functions

Functions that take or return other functions.

```fsharp
let apply f x = f x
```

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [F# Functions](https://docs.microsoft.com/dotnet/fsharp/language-reference/functions/)
