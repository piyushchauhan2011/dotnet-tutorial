# Shared Common Library

This folder contains shared utilities and libraries that can be used across multiple projects in the monorepo.

## Contents

- `BaseEntity.cs`: Abstract base class with common entity properties (Id, CreatedAt, UpdatedAt)
- `StringExtensions.cs`: Extension methods for string manipulation (e.g., ToSlug)

## Purpose

- Common helper classes
- Shared models
- Utility functions
- Extension methods
- Base classes

## Usage

Reference this project in other projects:

```xml
<ProjectReference Include="../../shared/Common/Common.csproj" />
```

## Example Usage

```csharp
using Common;

// Inherit from base entity
public class BlogPost : BaseEntity
{
    public string Title { get; set; }
    // ... other properties
}

// Use string extensions
string slug = "My Blog Post".ToSlug(); // "my-blog-post"
```
