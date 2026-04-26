# TaskFlow — Task Management System

**Course:** SE 670-54 — Fundamentals of Software Quality Assurance  
**Team:** Usama Hashmi, Elias Gomez Marroquin  
**Institution:** St. Cloud State University, Spring 2026

A full-stack task management application built with ASP.NET Core 10 Web API and Blazor WebAssembly, developed as a capstone QA exercise demonstrating software quality assurance principles across a Clean Architecture system.

---

## Architecture

Clean Architecture with CQRS. Dependency flow: `Domain ← Application ← Infrastructure ← API ← Client`

| Layer | Project | Description |
|---|---|---|
| Domain | `src/TaskFlow.Domain` | Entities (`User`, `TaskItem`, `AuditLog`), repository interfaces, domain exceptions. Zero NuGet dependencies. |
| Application | `src/TaskFlow.Application` | MediatR commands/queries/handlers, DTOs, FluentValidation |
| Infrastructure | `src/TaskFlow.Infrastructure` | EF Core + SQLite, repository implementations, JWT, BCrypt |
| API | `src/TaskFlow.API` | ASP.NET Core 10 controllers, audit middleware, Scalar API docs |
| Client | `src/TaskFlow.Client` | Blazor WebAssembly, MudBlazor UI, JWT auth state provider |

---

## Tech Stack

- **.NET 10** — ASP.NET Core Web API + Blazor WebAssembly
- **EF Core + SQLite** — persistence
- **MediatR** — CQRS command/query dispatch
- **MudBlazor** — Blazor component library
- **JWT** — access tokens (15 min) + refresh tokens (7 days)
- **BCrypt** — password hashing
- **xUnit + Moq + FluentAssertions** — unit and integration testing
- **bUnit** — Blazor component testing
- **Coverlet** — code coverage

---

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Run the application

```bash
dotnet run --project src/TaskFlow.API
```

- App: `https://localhost:5001`
- Scalar API docs: `https://localhost:5001/scalar`

A default admin account is seeded automatically on first startup:

| Field | Value |
|---|---|
| Email | `admin@taskflow.com` |
| Password | `Admin123!` |

The Admin nav link and `/admin` page (Users + Audit Logs) are only visible after logging in with an Admin-role account.

### Database migrations

```bash
dotnet ef migrations add <MigrationName> --project src/TaskFlow.Infrastructure --startup-project src/TaskFlow.API
dotnet ef database update --project src/TaskFlow.Infrastructure --startup-project src/TaskFlow.API
```

---

## Build & Test

```bash
# Build all 10 projects
dotnet build

# Run all 93 tests
dotnet test

# Run a specific test project
dotnet test tests/TaskFlow.Domain.Tests
dotnet test tests/TaskFlow.Application.Tests
dotnet test tests/TaskFlow.Infrastructure.Tests
dotnet test tests/TaskFlow.API.Tests
dotnet test tests/TaskFlow.Client.Tests

# Run with code coverage
dotnet test --collect:"XPlat Code Coverage"
```

---

## Test Results

| Test Project | Tests | Type |
|---|---|---|
| `TaskFlow.Domain.Tests` | 20 | Unit — pure domain logic, no mocking |
| `TaskFlow.Application.Tests` | 32 | Unit — Moq-mocked repositories and services |
| `TaskFlow.Infrastructure.Tests` | 15 | Integration — real EF Core with in-memory SQLite |
| `TaskFlow.API.Tests` | 21 | Integration — full HTTP pipeline via `WebApplicationFactory` |
| `TaskFlow.Client.Tests` | 5 | Component — Blazor rendering via bUnit |
| **Total** | **93** | **All pass** |

### Coverage

| Layer | Line Coverage | Target |
|---|---|---|
| `TaskFlow.Domain` | 77.98% | ≥ 70% ✓ |
| `TaskFlow.Application` | 90.41% | ≥ 60% ✓ |

---

## API Endpoints

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/api/auth/register` | — | Register a new user |
| POST | `/api/auth/login` | — | Login and receive tokens |
| POST | `/api/auth/refresh` | — | Refresh access token |
| GET | `/api/tasks` | User | List tasks (`?search=&status=&priority=`) |
| POST | `/api/tasks` | User | Create a task |
| GET | `/api/tasks/{id}` | User | Get task by ID |
| PUT | `/api/tasks/{id}` | User | Update a task |
| DELETE | `/api/tasks/{id}` | User | Delete a task |
| PATCH | `/api/tasks/{id}/complete` | User | Mark task as complete |
| GET | `/api/admin/users` | Admin | List all users |
| PUT | `/api/admin/users/{id}/role` | Admin | Change a user's role |
| GET | `/api/admin/audit-logs` | Admin | View audit log |

---

## Project Documentation

| Document | Description |
|---|---|
| [`docs/Analysis.md`](docs/Analysis.md) | Analysis document — requirements, use cases, data model, context model |
| [`docs/DesignModels.md`](docs/DesignModels.md) | Design models — architecture, class diagram, ERD, state machine, sequence diagrams |
| [`docs/Slides.md`](docs/Slides.md) | Presentation slides outline with screenshot placeholders |
| [`docs/TestPlan.md`](docs/TestPlan.md) | Full QA test plan — scope, strategy, tools, coverage targets |
| [`docs/ManualTestCases.md`](docs/ManualTestCases.md) | 27 manual test cases across all features |
| [`docs/FinalReport.md`](docs/FinalReport.md) | Final QA report — results, coverage metrics, defect log, lessons learned |
