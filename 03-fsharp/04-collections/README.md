# F# Collections

## Learning Objectives

- Understand F# list, array, and sequence types
- Master list operations and functions
- Learn about sequence expressions
- Understand map, filter, fold operations
- Learn about F# collection modules (List, Array, Seq)

## Key Concepts

### Lists

```fsharp
let numbers = [1; 2; 3; 4; 5]
let doubled = List.map (fun x -> x * 2) numbers
```

### Sequences

```fsharp
let squares = seq { for i in 1..10 -> i * i }
```

### Collection Functions

- `List.map` - Transform elements
- `List.filter` - Filter elements
- `List.fold` - Aggregate elements
- `List.reduce` - Reduce to single value

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [F# Collections](https://docs.microsoft.com/dotnet/fsharp/language-reference/lists)
