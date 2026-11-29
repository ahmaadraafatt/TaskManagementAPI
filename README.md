# Task Management API

A RESTful Web API built with **ASP.NET Core 9** that allows users to manage tasks through CRUD operations, with support for task status filtering and data validation.

## Technologies Used

- C#
- ASP.NET Core 9 Web API
- Entity Framework Core 9
- SQL Server (LocalDB)
- LINQ
- Swagger / OpenAPI
- Data Annotations

## Features

- Create a new task.
- Retrieve all tasks.
- Retrieve a specific task by ID.
- Update an existing task.
- Delete a task.
- Filter tasks by status.
- Validate incoming request data.
- Handle invalid requests and missing resources.
- Use asynchronous database operations.

## Task Properties

Each task contains the following properties:

| Property | Type | Description |
|---|---|---|
| Id | int | Unique task identifier |
| Title | string | Task title (required, max 150 characters) |
| Description | string? | Optional task description |
| CreatedAt | DateTime | Task creation date |
| DueDate | DateTime? | Optional task deadline |
| Status | TaskItemStatus | Current task status |

### Task Status

The API supports three task statuses:

- `0` - NotStarted
- `1` - InProgress
- `2` - Completed

## API Endpoints

Base URL: `/api/Tasks`

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Tasks` | Get all tasks |
| GET | `/api/Tasks/{id}` | Get task by ID |
| POST | `/api/Tasks` | Create a new task |
| PUT | `/api/Tasks/{id}` | Update an existing task |
| DELETE | `/api/Tasks/{id}` | Delete a task |

### Filter Tasks by Status

Use the optional query parameter:

`GET /api/Tasks?taskItemStatus=1`

This returns tasks with the `InProgress` status.

## Example Request

### Create a Task

**POST** `/api/Tasks`

```json
{
  "title": "Learn ASP.NET Core",
  "description": "Practice building RESTful APIs",
  "dueDate": "2026-12-15T00:00:00",
  "status": 0
}
```

### Example Response

A successful creation returns `201 Created`, including the created task and a Location header pointing to the new resource.

## HTTP Status Codes

| Status Code | Description |
|---|---|
| 200 OK | Request completed successfully |
| 201 Created | Resource created successfully |
| 204 No Content | Update or deletion completed successfully |
| 400 Bad Request | Invalid request data |
| 404 Not Found | Requested task does not exist |

## Getting Started

### Prerequisites

- .NET 9 SDK
- SQL Server LocalDB
- Visual Studio or Visual Studio Code

### Installation

1. Clone the repository:

```bash
git clone [YOUR_REPOSITORY_URL](https://github.com/ahmaadraafatt/TaskManagementAPI.git)
```

2. Navigate to the project directory:

```bash
cd TaskManagementAPI
```

3. Update the connection string in `appsettings.json` if necessary:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=TaskManagementDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;"
  }
}
```

4. Apply database migrations using Package Manager Console:

```powershell
Update-Database
```

Or using the .NET CLI:

```bash
dotnet ef database update
```

5. Run the application:

```bash
dotnet run
```

6. Open Swagger UI using the URL displayed in the terminal, usually:

`https://localhost:<port>/swagger`

## Project Structure

```text
TaskManagementAPI/
│
├── Controllers/
│   └── TasksController.cs
│
├── Data/
│   └── ApplicationDbContext.cs
│
├── DTO/
│   └── TaskItemDTO.cs
│
├── Entities/
│   ├── TaskItem.cs
│   └── TaskItemStatus.cs
│
├── Migrations/
│
├── Properties/
│
├── Program.cs
├── appsettings.json
└── TaskManagementAPI.csproj
```

## What I Practiced

Through this project, I practiced:

- Building RESTful APIs using ASP.NET Core.
- Implementing CRUD operations.
- Working with Entity Framework Core and SQL Server.
- Using DTOs to handle incoming request data.
- Applying data validation with Data Annotations.
- Filtering data using LINQ.
- Handling HTTP responses and status codes.
- Using asynchronous programming with EF Core.
- Managing database migrations.
- Using Git and GitHub for version control.

## License

This project was created for learning and portfolio purposes.