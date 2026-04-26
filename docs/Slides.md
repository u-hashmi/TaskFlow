# Presentation Slides — TaskFlow Task Management System

**Course:** SE 670-54 — Fundamentals of Software Quality Assurance  
**Team:** Usama Hashmi, Elias Gomez Marroquin  
**Institution:** St. Cloud State University, Spring 2026

> **How to use this file:** Each `---` is a slide break. `> 📸 SCREENSHOT` blocks mark where to paste a screenshot into the final PowerPoint slide.

---

---

## Slide 1 — Title

# Quality Assurance of a RESTful API for Task Management

**TaskFlow**

SE 670-54 — Fundamentals of Software Quality Assurance

Usama Hashmi · Elias Gomez Marroquin

St. Cloud State University · Spring 2026

> 📸 SCREENSHOT — `src/TaskFlow.Client/wwwroot` logo or the running app landing page at `https://localhost:5001`

---

## Slide 2 — Overview & Problem Statement

### What We Built
A full-stack **task management application** — RESTful API (ASP.NET Core 10) + Blazor WebAssembly frontend — used as a vehicle to apply comprehensive software quality assurance.

### Problem
RESTful APIs evolve rapidly. Without a systematic QA framework:
- API changes introduce silent regressions
- Security vulnerabilities go undetected
- Business rule violations return wrong HTTP status codes

### Our Answer
A structured testing strategy covering **unit, integration, and component testing** across every architectural layer.

---

## Slide 3 — Architecture Overview

### Clean Architecture — 5 Layers

```
Client (Blazor WASM)
    ↓
API (ASP.NET Core 10)
    ↓
Infrastructure (EF Core + SQLite)
    ↓
Application (MediatR CQRS)
    ↓
Domain (Entities + Rules)  ← zero dependencies
```

**Key principle:** Dependencies only point inward. Domain has zero NuGet packages.

> 📸 SCREENSHOT — The Clean Architecture flowchart from `docs/DesignModels.md` rendered in a Mermaid viewer (e.g., VS Code Mermaid Preview, or GitHub preview of the file)

---

## Slide 4 — Technology Stack

| Layer | Technology |
|---|---|
| Backend API | ASP.NET Core 10 |
| Frontend | Blazor WebAssembly + MudBlazor |
| Database | SQLite + EF Core |
| CQRS | MediatR |
| Auth | JWT (15 min) + Refresh Tokens (7 days) |
| Password Hashing | BCrypt |
| Unit Testing | xUnit + Moq + FluentAssertions |
| Component Testing | bUnit |
| Coverage | Coverlet |
| API Docs | Scalar (`/scalar`) |

> 📸 SCREENSHOT — Scalar API documentation page at `https://localhost:5001/scalar` showing the endpoint list

---

## Slide 5 — Key Design Decisions

| Decision | Why It Matters for QA |
|---|---|
| Repository interfaces in Domain | Enables Moq-based unit testing of handlers — no real DB needed |
| CQRS via MediatR | Each handler is independently testable with a single `Handle()` call |
| SQLite in-memory for API tests | Same provider as production — avoids EF Core "multiple providers" conflict |
| Manual JWT parsing in Blazor WASM | `JwtSecurityTokenHandler` unavailable in WASM — must Base64url-decode manually |
| `EnsureOwnedBy()` on TaskItem | Ownership enforcement in Domain layer — tested without HTTP stack |

---

## Slide 6 — What We Tested (Scope)

### In Scope
- Domain entities: `User`, `TaskItem`, `AuditLog`
- All MediatR command and query handlers
- EF Core repository implementations
- All API endpoints (`/api/auth/*`, `/api/tasks/*`, `/api/admin/*`)
- Blazor `TaskCard` component
- Authentication flows, authorization, ownership isolation

### Out of Scope
- End-to-end browser automation (Playwright/Selenium)
- Performance and load testing
- Mobile responsiveness

---

## Slide 7 — Testing Strategy (The Pyramid)

```
        ▲
       /5\          Component Tests (bUnit)
      /   \         TaskCard rendering
     /-----\
    /  21   \       API Integration Tests (WebApplicationFactory)
   /         \      Full HTTP pipeline
  /-----+-----\
 /  15  |  32  \    Infrastructure + Application Unit Tests
/       |       \   EF Core repos | MediatR handlers (Moq)
/-------+---------\
/        20        \ Domain Unit Tests
/____________________\ Pure business logic, no mocking
```

| Level | Project | Tests | Isolation |
|---|---|---|---|
| Domain | `Domain.Tests` | 20 | Pure in-memory objects |
| Application | `Application.Tests` | 32 | Moq-mocked repositories |
| Infrastructure | `Infrastructure.Tests` | 15 | Real EF Core, in-memory SQLite |
| API | `API.Tests` | 21 | Full HTTP via WebApplicationFactory |
| Client | `Client.Tests` | 5 | bUnit component rendering |

---

## Slide 8 — Test Results

### All 93 Tests Pass

| Test Project | Tests | Result | Duration |
|---|---|---|---|
| `Domain.Tests` | 20 | ✅ Pass | ~75 ms |
| `Application.Tests` | 32 | ✅ Pass | ~110 ms |
| `Infrastructure.Tests` | 15 | ✅ Pass | ~1 s |
| `API.Tests` | 21 | ✅ Pass | ~7 s |
| `Client.Tests` | 5 | ✅ Pass | ~600 ms |
| **Total** | **93** | **✅ 0 failures** | **~9 s** |

> 📸 SCREENSHOT — Terminal output of `dotnet test` showing all five `Passed!` lines with 0 failures

---

## Slide 9 — Code Coverage

### Coverage Targets Met

| Layer | Measured By | Coverage | Target | Status |
|---|---|---|---|---|
| Domain | `Domain.Tests` | **77.98%** | ≥ 70% | ✅ |
| Application | `Application.Tests` | **90.41%** | ≥ 60% | ✅ |

Coverage collected via Coverlet: `dotnet test --collect:"XPlat Code Coverage"`

**What is covered:**
- All domain entity methods (`Create`, `Update`, `Complete`, `EnsureOwnedBy`, etc.)
- All 13 MediatR handlers (auth, task CRUD, admin commands and queries)
- All repository implementations via integration tests
- All 10 API controller actions via HTTP round-trips

> 📸 SCREENSHOT — Coverage XML summary or the Coverlet output showing line-rate values, e.g., from `TestResults/Domain/.../coverage.cobertura.xml` opened in a browser with ReportGenerator, or the terminal output of the coverage run

---

## Slide 10 — Defects Found & Resolved

6 defects identified and resolved — **5 caught by automated tests before manual testing**.

| ID | Severity | Component | Issue | Fix |
|---|---|---|---|---|
| DEF-001 | High | API.Tests | `PostAsJsonAsync` not found — build failed | Added missing `using System.Net.Http.Json` |
| DEF-002 | Medium | Client.Tests | `RenderComponent<T>()` obsolete in bUnit 2.7.2 | Replaced with `Render<T>()` |
| DEF-003 | Medium | Client.Tests | MudBlazor async disposal crash in bUnit teardown | Switched to `IAsyncLifetime` composition pattern |
| DEF-004 | High | API.Tests | "Multiple database providers registered" — all API tests failed | Removed both `DbContextOptions` and `AppDbContext`; used shared SQLite `:memory:` |
| DEF-005 | Medium | API | `CompleteTask` returned 500 instead of 400 | Changed `catch (InvalidOperationException)` → `catch (DomainException)` |
| DEF-006 | Medium | API `Program.cs` | `Migrate()` fails on in-memory SQLite in test env | Added env check: `EnsureCreated()` in Testing, `Migrate()` in production |

> 📸 SCREENSHOT — Terminal output of `dotnet test` failing (e.g., re-run with DEF-004 temporarily reintroduced) vs passing — or show the git diff for DEF-005 fix in `TasksController.cs`

---

## Slide 11 — Live Demo

### Demo Flow
1. Register a new account at `https://localhost:5001/register`
2. Create tasks with different priorities
3. Filter by priority / search by title
4. Mark a task complete — verify Complete button disappears
5. Attempt to complete the same task again via Scalar → confirm `400 Bad Request`
6. Log in as Admin → view Users and Audit Logs

> 📸 SCREENSHOT 1 — Dashboard showing a list of tasks with status chips (Pending / Completed) and priority labels
>
> 📸 SCREENSHOT 2 — Scalar API docs at `/scalar` with the `PATCH /api/tasks/{id}/complete` endpoint expanded, showing a `400` response body `{"error": "Task is already completed."}`
>
> 📸 SCREENSHOT 3 — Admin panel Audit Logs tab showing recent POST/DELETE entries

---

## Slide 12 — Manual Test Results

27 manual test cases executed across 6 categories. **All 27 pass.**

| Category | Cases | Result |
|---|---|---|
| Authentication | 9 | ✅ All pass |
| Task — Create | 4 | ✅ All pass |
| Task — Read / Search / Filter | 5 | ✅ All pass |
| Task — Update / Complete | 4 | ✅ All pass |
| Task — Delete | 1 | ✅ All pass |
| Admin Panel | 4 | ✅ All pass |
| **Total** | **27** | **✅ 0 failures** |

> 📸 SCREENSHOT — `docs/ManualTestCases.md` rendered in GitHub or VS Code showing the summary table at the bottom

---

## Slide 13 — Lessons Learned

1. **Clean Architecture pays off in testing**  
   Domain and Application layers have no EF Core dependency — unit tests are minimal and fast.

2. **Use the same DB provider in tests as production**  
   Mixing EF InMemory with SQLite triggers a hard-to-diagnose "multiple providers" runtime error (DEF-004).

3. **Domain exceptions must match API catch clauses**  
   Catching `InvalidOperationException` instead of `DomainException` caused a business rule violation to silently return 500 (DEF-005).

4. **bUnit + MudBlazor requires async disposal**  
   MudBlazor services implement `IAsyncDisposable` only — bUnit's sync teardown crashes without `IAsyncLifetime` composition (DEF-003).

5. **WASM has invisible platform constraints**  
   `System.IdentityModel.Tokens.Jwt` is unavailable in Blazor WASM — JWT must be manually decoded via Base64url.

6. **Automated tests caught 5 of 6 defects**  
   Only DEF-006 was caught outside the automated suite — reinforcing the value of comprehensive automated testing.

---

## Slide 14 — QA Outcomes Summary

### What Went Well
- Fast, isolated unit tests at Domain and Application layers
- `WebApplicationFactory` gave full-pipeline confidence (caught DEF-005)
- bUnit verified UI business rules invisible to API tests (complete button hidden)

### Areas for Improvement
- Infrastructure coverage is shallow (19.46%) — more edge-case repo tests needed
- Only `TaskCard` has component tests — Dashboard, Login, Admin pages untested
- No end-to-end browser tests (Playwright) — would catch Blazor rendering failures

---

## Slide 15 — Conclusion

### TaskFlow QA by the Numbers

| Metric | Result |
|---|---|
| Automated tests | **93 — 0 failures** |
| Domain line coverage | **77.98%** (target ≥ 70%) |
| Application line coverage | **90.41%** (target ≥ 60%) |
| Manual test cases | **27 — 0 failures** |
| Defects found & resolved | **6 — 0 open** |

### Key Takeaway
A layered testing strategy — **unit → integration → component** — gives rapid feedback at every level while providing realistic end-to-end confidence. Clean Architecture made every layer independently testable from day one.

---

## Questions?

**Usama Hashmi · Elias Gomez Marroquin**  
SE 670-54 — St. Cloud State University · Spring 2026

> 📸 SCREENSHOT — Final running app Dashboard showing a clean task list, or the `dotnet test` all-green terminal output
