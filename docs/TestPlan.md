# Test Plan — TaskFlow Task Management System

**Course:** SE 670-54 — Fundamentals of Software Quality Assurance  
**Team:** Usama Hashmi, Elias Gomez Marroquin  
**Date:** April 2026  
**Version:** 1.0

---

## 1. Objectives

This test plan defines the quality assurance strategy for TaskFlow, a RESTful task management API with a Blazor WebAssembly frontend. The testing objectives are:

1. Verify that all domain business rules are enforced correctly.
2. Confirm that application command and query handlers behave correctly under both happy-path and error-path scenarios.
3. Validate that infrastructure repositories persist and retrieve data accurately.
4. Ensure that all API endpoints return correct HTTP status codes, response bodies, and enforce authentication and authorization.
5. Verify that Blazor UI components render correctly with realistic task data.
6. Achieve ≥ 70% line coverage on the Domain and Application layers.

---

## 2. Scope

### In Scope
- Domain entities: `User`, `TaskItem`, `AuditLog`
- Application layer: all MediatR command and query handlers
- Infrastructure layer: EF Core repository implementations (`UserRepository`, `TaskRepository`, `AuditLogRepository`)
- API endpoints: `/api/auth/*`, `/api/tasks/*`, `/api/admin/*`
- Blazor component: `TaskCard`
- Authentication flows: registration, login, token refresh, access-token protection
- Authorization: user ownership isolation (403 when accessing another user's task), admin-only routes

### Out of Scope
- End-to-end browser automation (Selenium / Playwright)
- Performance and load testing
- Mobile responsiveness
- Deployment pipeline validation

---

## 3. Test Types and Strategy

### 3.1 Unit Tests — Domain Layer (`TaskFlow.Domain.Tests`)

Tests pure business logic with no external dependencies. No mocking required; all assertions use in-memory object graphs.

| Focus area | Examples |
|---|---|
| `TaskItem` entity behavior | Complete sets status, throws `DomainException` if already completed, `EnsureOwnedBy` throws on mismatch |
| `User` aggregate behavior | Refresh token validity, role changes, token revocation |

**Target:** ≥ 75% line coverage on `TaskFlow.Domain`.

### 3.2 Unit Tests — Application Layer (`TaskFlow.Application.Tests`)

Tests MediatR handlers in isolation using `Moq`-mocked repository interfaces and service interfaces. No database or HTTP involved.

| Focus area | Examples |
|---|---|
| Auth handlers | `RegisterUserCommandHandler`, `LoginUserCommandHandler`, `RefreshTokenCommandHandler` |
| Task CRUD handlers | `CreateTaskCommandHandler`, `UpdateTaskCommandHandler`, `DeleteTaskCommandHandler`, `CompleteTaskCommandHandler` |
| Query handlers | `GetTaskListQueryHandler` (filter/search logic), `GetTaskByIdQueryHandler` |

**Target:** ≥ 60% line coverage on `TaskFlow.Application`.

### 3.3 Integration Tests — Infrastructure Layer (`TaskFlow.Infrastructure.Tests`)

Tests EF Core repository implementations against a real in-memory SQLite database. Verifies LINQ queries, ownership filtering, and persistence behavior.

| Focus area | Examples |
|---|---|
| `TaskRepository` | Filter by status/priority, search in title, return only current user's tasks |
| `UserRepository` | Case-insensitive email lookup, refresh-token lookup |

### 3.4 Integration Tests — API Layer (`TaskFlow.API.Tests`)

Full HTTP round-trips using `WebApplicationFactory<Program>` with an in-memory SQLite database. Tests exercise the complete request pipeline: routing → authentication middleware → controller → MediatR → repository → response.

| Focus area | Examples |
|---|---|
| Auth flows | Register → login → token refresh; duplicate email → 409; wrong password → 401 |
| Task CRUD | Create returns 201 + body; update own task → 200; delete → 204 then 404 |
| Authorization | Access other user's task → 403; admin-only endpoints without admin role → 403; no token → 401 |
| Business rules | Complete already-completed task → 400; search filter returns matching subset |

### 3.5 Component Tests — Client Layer (`TaskFlow.Client.Tests`)

Tests Blazor `TaskCard` component rendering using bUnit. Verifies correct HTML output for various task states without running a browser.

| Focus area | Examples |
|---|---|
| Content rendering | Title appears, status chip label appears, priority label appears |
| Conditional UI | Complete button absent for completed tasks; present for pending tasks |

---

## 4. Tools and Environment

| Tool | Version | Purpose |
|---|---|---|
| .NET SDK | 10.0.107 | Runtime and build toolchain |
| xUnit | 2.5.3 | Test framework for all non-UI tests |
| Moq | 4.20 | Repository and service mocking in unit tests |
| FluentAssertions | 8.9.0 | Readable assertion syntax |
| coverlet.collector | * (latest) | XPlat code coverage data collection |
| Microsoft.AspNetCore.Mvc.Testing | 10.0.7 | WebApplicationFactory for API integration tests |
| Microsoft.Data.Sqlite | 10.0.7 | In-memory SQLite for test isolation |
| bUnit | 2.7.2 | Blazor component testing |
| MudBlazor | 7.x | UI library (registered in bUnit context) |

**CI invocation:** `dotnet test --collect:"XPlat Code Coverage"`

---

## 5. Test Data Strategy

### Automated Tests
- **Domain / Application tests:** create in-memory object instances with factory methods (`User.Create(...)`, `TaskItem.Create(...)`).
- **Infrastructure tests:** seed a fresh EF Core in-memory SQLite database per test class.
- **API integration tests:** each test registers a unique email address (`Guid.NewGuid()` suffix) to prevent cross-test conflicts. A single SQLite `:memory:` connection is shared across the `WebApplicationFactory` instance.
- **Component tests:** create `TaskDto` records inline using a private `MakeDto()` helper.

### Manual Tests
- Use the running application at `https://localhost:5001`.
- Pre-seeded credentials: a default Admin account is created automatically on first startup if no Admin exists.
  - **Email:** `admin@taskflow.com` **Password:** `Admin123!`
- Regular user accounts are registered fresh via the Register page or API during testing.
- Admin testing uses the seeded account above. The Admin nav link and `/admin` page are only visible to users with the Admin role.

---

## 6. Entry and Exit Criteria

### Entry Criteria
- `dotnet build` completes with 0 errors across all 10 projects.
- All project references and NuGet packages resolve successfully.
- The SQLite migration baseline exists (`db.Database.EnsureCreated()` succeeds in testing environment).

### Exit Criteria
- All 93 automated tests pass (`Failed: 0`).
- Domain layer line coverage ≥ 70%.
- Application layer line coverage ≥ 60%.
- All manual test cases have been executed and documented with Actual Results and Status.
- No open P1 (blocker) defects.

---

## 7. Roles and Responsibilities

| Name | Role | Responsibilities |
|---|---|---|
| Usama Hashmi | Lead Developer / QA Engineer | Domain, Application, Infrastructure, API layers; unit + integration tests; coverage reporting |
| Elias Gomez Marroquin | Frontend Developer / QA Engineer | Blazor Client layer; bUnit component tests; manual UI testing; documentation review |

---

## 8. Risk Mitigation

| Risk | Likelihood | Impact | Mitigation |
|---|---|---|---|
| EF Core provider conflicts in tests | High | High | Use SQLite in-memory (same provider as production) rather than EF InMemory provider |
| JWT token expiry during test runs | Low | Medium | Tests generate fresh tokens per test method; access token TTL is 15 minutes |
| bUnit incompatibility with MudBlazor async disposal | Medium | Low | Use `IAsyncLifetime` composition pattern; suppress `InvalidOperationException` on teardown |
| Shared `WebApplicationFactory` state leaking between tests | Medium | High | Each test registers unique emails; factory uses a single connection per factory instance |
| WASM-incompatible JWT parsing library | Medium | Medium | Blazor client manually Base64-decodes JWT payload instead of using `JwtSecurityTokenHandler` |

---

## 9. Coverage Metrics

Coverage is collected per test project using Coverlet. The following targets apply to source layers:

| Source Layer | Test Project | Target |
|---|---|---|
| `TaskFlow.Domain` | `TaskFlow.Domain.Tests` | ≥ 70% line coverage |
| `TaskFlow.Application` | `TaskFlow.Application.Tests` | ≥ 60% line coverage |
| `TaskFlow.Infrastructure` | `TaskFlow.Infrastructure.Tests` | ≥ 50% line coverage |
| `TaskFlow.API` controllers | `TaskFlow.API.Tests` | ≥ 80% of controller actions exercised |
| `TaskFlow.Client` components | `TaskFlow.Client.Tests` | Core components rendered without errors |

Actual measured values are reported in the Final Report after all tests are executed.

---

## 10. Test Schedule

| Phase | Activity | Week |
|---|---|---|
| 1 | Domain + Application unit tests | 3 |
| 2 | Infrastructure integration tests | 4 |
| 3 | API end-to-end integration tests | 5 |
| 4 | bUnit component tests | 5 |
| 5 | Manual test execution + documentation | 6 |
| 6 | Coverage reporting + final report | 7 |
