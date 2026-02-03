# C# Fundamentals Learning Guide

## Overview

This guide covers the essential C# language features you need to master before moving to .NET ecosystem topics.

## Learning Path

### 1. Basics (Week 1)
- Variables and data types
- Operators and expressions
- Type conversion
- String operations

**Key Concepts:**
- Value types vs reference types
- Nullable types
- String interpolation

**Practice:**
- Complete exercises in `01-csharp-fundamentals/01-basics/exercises/`
- Build a simple calculator

### 2. Control Flow (Week 1)
- If/else statements
- Switch expressions
- Loops (for, while, foreach)
- Break and continue

**Key Concepts:**
- Pattern matching in switch
- Loop optimization
- Nested loops

**Practice:**
- Build a menu-driven console application
- Implement a number guessing game

### 3. Object-Oriented Programming (Week 2)
- Classes and objects
- Inheritance
- Polymorphism
- Interfaces
- Abstract classes

**Key Concepts:**
- Encapsulation
- Method overriding
- Interface segregation
- SOLID principles introduction

**Practice:**
- Design a class hierarchy (e.g., Animal -> Dog, Cat)
- Implement interfaces for different behaviors

### 4. Collections and LINQ (Week 2)
- Lists, Dictionaries, HashSets
- LINQ queries
- Collection operations

**Key Concepts:**
- IEnumerable vs IQueryable
- Deferred execution
- Query syntax vs method syntax

**Practice:**
- Filter and transform data collections
- Build a data analysis tool

### 5. Delegates and Events (Week 3)
- Delegates
- Events
- Lambda expressions
- Func and Action

**Key Concepts:**
- Event-driven programming
- Callback patterns
- Functional programming concepts

**Practice:**
- Build an event-driven application
- Implement observer pattern

### 6. Async/Await (Week 3)
- Asynchronous programming
- Task and Task<T>
- Async best practices

**Key Concepts:**
- Non-blocking I/O
- ConfigureAwait
- Cancellation tokens

**Practice:**
- Build an async file processor
- Implement parallel data fetching

### 7. Generics (Week 4)
- Generic classes and methods
- Constraints
- Generic collections

**Key Concepts:**
- Type safety
- Code reuse
- Generic constraints

**Practice:**
- Build a generic repository
- Implement generic algorithms

### 8. Exception Handling (Week 4)
- Try-catch-finally
- Custom exceptions
- Exception best practices

**Key Concepts:**
- Exception hierarchy
- When to catch exceptions
- Resource disposal

**Practice:**
- Add error handling to existing projects
- Create custom exception types

### 9. Advanced Features (Week 5)
- Records
- Pattern matching
- Nullable reference types
- Init-only properties

**Key Concepts:**
- Modern C# features
- Value-based equality
- Null safety

**Practice:**
- Refactor code to use records
- Implement pattern matching solutions

## Study Tips

1. **Code Every Day** - Practice is essential
2. **Read Code** - Study well-written C# projects
3. **Build Projects** - Apply concepts in real projects
4. **Review Regularly** - Revisit previous topics
5. **Join Communities** - Stack Overflow, Reddit r/csharp

## Common Pitfalls

1. **Not understanding value vs reference types** - Leads to unexpected behavior
2. **Misusing async/await** - Can cause deadlocks
3. **Ignoring null safety** - Causes NullReferenceException
4. **Overusing LINQ** - Can impact performance
5. **Not handling exceptions properly** - Swallowing exceptions

## Resources

- [Microsoft C# Documentation](https://docs.microsoft.com/dotnet/csharp/)
- [C# Coding Conventions](https://docs.microsoft.com/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- [C# Language Specification](https://docs.microsoft.com/dotnet/csharp/language-reference/language-specification/)

## Next Steps

After completing C# fundamentals:
1. Review and practice weak areas
2. Build a small project combining multiple concepts
3. Move to .NET Ecosystem modules
4. Start learning ASP.NET Core
