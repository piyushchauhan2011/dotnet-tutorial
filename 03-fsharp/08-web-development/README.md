# F# Web Development

## Learning Objectives

- Build web APIs with F#
- Understand Giraffe and Saturn frameworks
- Learn about F# web development patterns
- Master functional web development
- Understand routing and handlers

## Key Concepts

### Giraffe

Giraffe is a functional web framework for ASP.NET Core.

```fsharp
let webApp =
    choose [
        route "/" >=> text "Hello World"
        route "/api/users" >=> getUsers
    ]
```

### Saturn

Saturn is a web framework built on top of Giraffe.

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [Giraffe](https://github.com/giraffe-fsharp/Giraffe)
- [Saturn](https://saturnframework.org/)
