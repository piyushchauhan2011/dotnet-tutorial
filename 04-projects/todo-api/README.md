# Todo API Project

A RESTful API for managing todo items built with ASP.NET Core Web API.

## Features

- CRUD operations for todos
- Mark todos as complete/incomplete
- Filter todos by status
- In-memory storage (can be extended to use database)
- Web UI for viewing todos
- RESTful API with Swagger documentation
- Comprehensive test suite (unit, integration, e2e)

## Project Structure

```
todo-api/
├── Controllers/
│   ├── HomeController.cs
│   └── TodosController.cs
├── Models/
│   ├── CreateTodoRequest.cs
│   ├── Todo.cs
│   └── UpdateTodoRequest.cs
├── Services/
│   ├── ITodoService.cs
│   └── TodoService.cs
├── Views/
│   ├── Home/
│   │   └── Index.cshtml
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   ├── _ViewImports.cshtml
│   │   └── _ViewStart.cshtml
│   └── _ViewImports.cshtml
├── Program.cs
├── todo-api.csproj
├── TodoApi.UnitTests/
├── TodoApi.IntegrationTests/
└── TodoApi.E2ETests/
```

## Running the Project

```bash
cd 04-projects/todo-api
dotnet run
```

- **Web UI**: Available at `http://localhost:5000` (shows todo list)
- **API**: Available at `https://localhost:5001` or `http://localhost:5000`
- **Swagger UI**: `https://localhost:5001/swagger` or `http://localhost:5000/swagger`

## API Endpoints

- `GET /api/todos` - Get all todos
- `GET /api/todos/{id}` - Get todo by ID
- `POST /api/todos` - Create new todo
- `PUT /api/todos/{id}` - Update todo
- `DELETE /api/todos/{id}` - Delete todo
- `PATCH /api/todos/{id}/complete` - Mark todo as complete
- `PATCH /api/todos/{id}/incomplete` - Mark todo as incomplete

## Testing

This project includes comprehensive test coverage with unit, integration, and end-to-end (e2e) tests.

### Prerequisites

- .NET 10.0 SDK
- For e2e tests: PowerShell (install via `brew install --cask powershell` on macOS)

### Running Tests

#### All Tests
```bash
# From the solution root
dotnet test

# Or from the todo-api directory
cd 04-projects/todo-api
dotnet test ../TodoApi.UnitTests/TodoApi.UnitTests.csproj
dotnet test ../TodoApi.IntegrationTests/TodoApi.IntegrationTests.csproj
dotnet test ../TodoApi.E2ETests/TodoApi.E2ETests.csproj
```

#### Unit Tests (10 tests)
Test the business logic in services and controllers.
```bash
dotnet test TodoApi.UnitTests/TodoApi.UnitTests.csproj
```

#### Integration Tests (8 tests)
Test the full API stack with in-memory server.
```bash
dotnet test TodoApi.IntegrationTests/TodoApi.IntegrationTests.csproj
```

#### E2E Tests (2 tests)
Test the UI and API through browser automation.
```bash
# Install Playwright browsers (one-time setup)
cd TodoApi.E2ETests
pwsh bin/Debug/net10.0/playwright.ps1 install

# Start the app in background
cd ../todo-api
dotnet run &

# Run e2e tests
cd ../TodoApi.E2ETests
dotnet test

# For UI mode (visible browser)
dotnet test --filter "HomePage_LoadsAndShowsTodos"
```

### Test Coverage

- **Unit Tests**: Service methods, CRUD operations, edge cases
- **Integration Tests**: API endpoints, HTTP responses, data flow
- **E2E Tests**: Browser interactions, page rendering, API calls from UI

## Learning Objectives

- RESTful API design
- Controller patterns
- Service layer architecture
- Model validation
- HTTP status codes
- MVC with Razor views
- Unit testing with xUnit
- Integration testing with WebApplicationFactory
- E2E testing with Playwright
