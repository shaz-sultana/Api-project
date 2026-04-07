# Task Manager API — ASP.NET Core 8

A clean, production-patterned REST API using:
- **ASP.NET Core 8** (Web API)
- **Entity Framework Core** (ORM)
- **SQLite** (zero-install local database)
- **Swagger UI** (built-in API explorer)

---

## Project Structure

```
TaskManagerAPI/
├── Controllers/
│   └── TasksController.cs     ← HTTP layer (thin, no business logic)
├── Services/
│   ├── ITaskService.cs        ← Interface (contract)
│   └── TaskService.cs         ← Business logic + DB operations
├── Data/
│   └── AppDbContext.cs        ← EF Core DbContext (DB session)
├── Models/
│   └── TaskItem.cs            ← Entity (maps to DB table)
├── DTOs/
│   └── TaskDto.cs             ← Data Transfer Objects
├── Program.cs                 ← App entry point + DI registration
└── TaskManagerAPI.csproj
```

---

## Quick Start (VS Code)

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- VS Code + C# Dev Kit extension

### Run the app

```bash
# 1. Restore packages
dotnet restore

# 2. Run the app
dotnet run

# 3. Open Swagger UI in browser
# http://localhost:5000  (or check terminal for the actual port)
```

---

## API Endpoints

| Method | URL              | Description         |
|--------|------------------|---------------------|
| GET    | /api/tasks       | Get all tasks       |
| GET    | /api/tasks/{id}  | Get task by ID      |
| POST   | /api/tasks       | Create a new task   |
| PUT    | /api/tasks/{id}  | Update a task       |
| DELETE | /api/tasks/{id}  | Delete a task       |

---

## Example Requests

### Create a Task
```json
POST /api/tasks
{
  "title": "Build REST API",
  "description": "Implement CRUD with EF Core",
  "priority": 3
}
```

### Update a Task
```json
PUT /api/tasks/1
{
  "title": "Build REST API",
  "description": "Done!",
  "isCompleted": true,
  "priority": 3
}
```

---

## Key Patterns Used (Interview Topics)

1. **Dependency Injection** — `ITaskService` injected into controller
2. **Repository/Service Pattern** — DB logic separated from HTTP layer
3. **DTO Pattern** — separate input/output models from Entity
4. **Async/Await** — all DB calls are non-blocking
5. **RESTful conventions** — correct HTTP verbs + status codes
6. **EF Core** — Code-First with migrations + seed data
