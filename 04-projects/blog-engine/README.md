# Blog Engine Project

A full-stack blog engine built with ASP.NET Core MVC.

## Features

- Create, read, update, delete blog posts
- View blog posts list
- Individual post pages
- Simple in-memory storage
- Shared common utilities
- Unit and integration tests with shared test utilities

## Project Structure

```
blog-engine/
├── Controllers/
│   └── BlogController.cs
├── Models/
│   └── BlogPost.cs
├── Views/
│   └── Blog/
│       ├── Index.cshtml
│       ├── Details.cshtml
│       ├── Create.cshtml
│       └── Edit.cshtml
├── Services/
│   └── IBlogService.cs
│   └── BlogService.cs
├── Program.cs
└── blog-engine.csproj
```

## Shared Dependencies

This project uses shared common code and test utilities:

- `shared/Common/`: Base entities and utility extensions
- `shared/Tests.Common/`: Test data builders and helpers

## Running the Project

```bash
cd 04-projects/blog-engine
dotnet run
```

Application will be available at `https://localhost:5001` or `http://localhost:5000`

## Running Tests

```bash
# Unit tests
cd 04-projects/BlogEngine.UnitTests
dotnet test

# Integration tests
cd 04-projects/BlogEngine.IntegrationTests
dotnet test
```

## Learning Objectives

- MVC pattern implementation
- Razor views
- Model binding
- Form handling
- View models
- Dependency injection
- Unit testing with xUnit
- Integration testing with WebApplicationFactory
- Shared code organization
- Test data builders
