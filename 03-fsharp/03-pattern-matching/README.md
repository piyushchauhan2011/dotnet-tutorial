# Pattern Matching in F#

## Learning Objectives

- Master match expressions
- Understand discriminated unions
- Learn about pattern matching with lists
- Understand active patterns
- Learn about exhaustive pattern matching

## Key Concepts

### Match Expressions

```fsharp
match value with
| pattern1 -> result1
| pattern2 -> result2
| _ -> defaultResult
```

### Discriminated Unions

```fsharp
type Shape =
    | Circle of float
    | Rectangle of float * float
```

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [Pattern Matching](https://docs.microsoft.com/dotnet/fsharp/language-reference/pattern-matching)
