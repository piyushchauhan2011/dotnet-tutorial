# Shared Test Utilities

This folder contains shared testing utilities and helpers.

## Contents

- `TestDataBuilder.cs`: Abstract base class for creating test data builders with fluent interface

## Purpose

- Test base classes
- Mock helpers
- Test data builders
- Assertion helpers
- Test fixtures

## Usage

Reference this project in test projects:

```xml
<ProjectReference Include="../../shared/Tests.Common/Tests.Common.csproj" />
```

## Example Usage

```csharp
using Tests.Common;

public class BlogPostBuilder : TestDataBuilder<BlogPost>
{
    protected override BlogPost CreateEntity()
    {
        return new BlogPost
        {
            Title = "Test Post",
            Content = "Test content",
            Author = "Test Author"
        };
    }

    public BlogPostBuilder WithTitle(string title)
    {
        Entity.Title = title;
        return this;
    }
}

// Usage in tests
var post = new BlogPostBuilder()
    .WithTitle("Custom Title")
    .Build();
```
