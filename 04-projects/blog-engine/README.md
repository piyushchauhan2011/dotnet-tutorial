# Blog Engine Project

A full-stack blog engine built with ASP.NET Core MVC.

## Features

- Create, read, update, delete blog posts
- View blog posts list
- Individual post pages
- Simple in-memory storage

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
│       └── Details.cshtml
├── Services/
│   └── IBlogService.cs
│   └── BlogService.cs
├── Program.cs
└── blog-engine.csproj
```

## Running the Project

```bash
cd 04-projects/blog-engine
dotnet run
```

Application will be available at `https://localhost:5001` or `http://localhost:5000`

## Learning Objectives

- MVC pattern implementation
- Razor views
- Model binding
- Form handling
- View models
