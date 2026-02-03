# Async Programming in F#

## Learning Objectives

- Understand async workflows in F#
- Master async/let! syntax
- Learn about Async.Parallel
- Understand cancellation tokens
- Learn about F# async vs C# async

## Key Concepts

### Async Workflows

```fsharp
let asyncOperation = async {
    do! Async.Sleep(1000)
    return "Done"
}
```

### Async Execution

```fsharp
let result = asyncOperation |> Async.RunSynchronously
```

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [Async Programming in F#](https://docs.microsoft.com/dotnet/fsharp/tutorials/asynchronous-and-concurrent-programming/async)
