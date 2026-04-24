# TaskManager (C# Console App)

This project is a beginner-friendly backend-style app written in C# using .NET.

It helps you practice core backend skills:

- modeling data with classes and enums
- separating UI from business logic
- using LINQ for querying
- persisting data in JSON
- handling nullable values and default values

## What This App Does

The console menu lets you:

- add tasks
- list all tasks
- complete tasks
- delete tasks
- filter tasks by category
- search tasks by title or description

## Project Structure

- Program.cs: Console UI and menu flow
- TaskService.cs: Business logic (CRUD, search, filtering, counters, startup loading)
- Task.cs: Task model
- Category.cs: Category model
- Priority.cs: Priority enum (Low, Medium, High)
- FileStorage.cs: JSON file read/write helper
- tasks.json: persisted task data

## Important Learning Concepts

## 1) Layering

The app has a simple layered design:

- presentation layer: Program.cs
- service layer: TaskService.cs
- persistence layer: FileStorage.cs

Why this matters:

- easier to maintain
- easier to test
- easier to replace storage later (for example with a database)

## 2) Persistence Lifecycle

The app now does both:

- load tasks from tasks.json at startup
- save after changes (create, update, complete, delete, clear completed)

That means your data survives app restarts.

## 3) ID Management

After loading data, next IDs are calculated from existing records:

- next task ID = max task ID + 1
- next category ID = max category ID + 1

This avoids ID collisions.

## 4) LINQ Queries

You are already using LINQ in realistic ways:

- Where for filtering
- Count for aggregates
- FirstOrDefault for lookups
- Max for ID calculations
- GroupBy for deduplicating categories from loaded tasks

## 5) Nullability and Safety

You use nullable references and null checks such as:

- Category? for optional categories
- task.Category? checks during filtering and display

This is a core C# backend skill.

## How To Run

From this folder:

```bash
dotnet build
dotnet run
```

## Suggested Learning Exercises

1. Add an Edit Task menu option that calls UpdateTask.
2. Add validation (minimum title length, no all-whitespace title).
3. Add due dates to Task and show overdue tasks.
4. Sort listing by priority and then by CreatedAt.
5. Add a "Show stats" menu option (total, completed, pending, by priority).
6. Move from JSON file to SQLite using Entity Framework Core.

## Backend Thinking Tips

- Keep Program.cs focused on input/output only.
- Keep rules and data logic in TaskService.
- Keep storage code isolated (FileStorage).
- Avoid duplicating logic across layers.

## Notes About Current Behavior

- Category filtering is case-insensitive.
- Category names are deduplicated case-insensitively in the service.
- Empty category names are rejected in the service.

## Where To Go Next

If you continue with C# backend development, great next steps are:

- ASP.NET Core Web API
- dependency injection
- configuration and appsettings
- logging and exception handling
- database access with EF Core
