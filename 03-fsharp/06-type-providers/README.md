# Type Providers

## Learning Objectives

- Understand what type providers are
- Learn about built-in type providers
- Master JSON and XML type providers
- Understand SQL type providers
- Learn about custom type providers

## Key Concepts

Type providers generate types at compile time based on external data sources.

### JSON Type Provider

```fsharp
type Person = JsonProvider<"person.json">
```

### SQL Type Provider

```fsharp
type Db = SqlDataProvider<"connectionString">
```

## Examples

See the `examples/` folder for code demonstrations.

## Further Reading

- [Type Providers](https://docs.microsoft.com/dotnet/fsharp/tutorials/type-providers/)
