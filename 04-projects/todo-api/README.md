# Todo API Project

A RESTful API for managing todo items built with ASP.NET Core Web API.

## Features

- CRUD operations for todos
- Mark todos as complete/incomplete
- Filter todos by status
- In-memory storage (can be extended to use database)

## Project Structure

```
todo-api/
├── Controllers/
│   └── TodosController.cs
├── Models/
│   └── Todo.cs
├── Services/
│   └── ITodoService.cs
│   └── TodoService.cs
├── Program.cs
└── todo-api.csproj
```

## Running the Project

```bash
cd 04-projects/todo-api
dotnet run
```

API will be available at `https://localhost:5001` or `http://localhost:5000`

## API Endpoints

- `GET /api/todos` - Get all todos
- `GET /api/todos/{id}` - Get todo by ID
- `POST /api/todos` - Create new todo
- `PUT /api/todos/{id}` - Update todo
- `DELETE /api/todos/{id}` - Delete todo
- `PATCH /api/todos/{id}/complete` - Mark todo as complete
- `PATCH /api/todos/{id}/incomplete` - Mark todo as incomplete

## Learning Objectives

- RESTful API design
- Controller patterns
- Service layer architecture
- Model validation
- HTTP status codes
