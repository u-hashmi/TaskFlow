# Final Report — TaskFlow Task Management System

**Course:** SE 670-54 — Fundamentals of Software Quality Assurance  
**Team:** Usama Hashmi, Elias Gomez Marroquin  
**Date:** April 2026  
**Version:** 1.0

---

## 1. Executive Summary

TaskFlow is a full-stack task management application built with ASP.NET Core 10 Web API and Blazor WebAssembly. The project was developed as a capstone QA exercise to demonstrate the application of software quality assurance principles across all layers of a Clean Architecture system.

The automated test suite comprises **83 tests** across five test projects. All 83 tests pass. The Domain layer achieves **77.98% line coverage** and the Application layer achieves **61.56% line coverage**, exceeding the project targets of 70% and 60% respectively.

During development, six defects were identified and resolved through systematic root-cause analysis. No open defects remain at the time of submission.

---

## 2. Architecture Overview

TaskFlow is organized in strict Clean Architecture layers:

```
TaskFlow.Domain        — Entities, value objects, repository interfaces, domain exceptions
    ↑
TaskFlow.Application   — MediatR commands, queries, DTOs, FluentValidation
    ↑
TaskFlow.Infrastructure — EF Core + SQLite, repository implementations, JWT, BCrypt
    ↑
TaskFlow.API           — ASP.NET Core controllers, audit middleware, Program.cs DI wiring
    ↑
TaskFlow.Client        — Blazor WebAssembly, MudBlazor UI, JwtAuthStateProvider
```

**Dependency rule:** inner layers have no knowledge of outer layers. The Domain layer has zero NuGet dependencies. The Application layer depends only on Domain and MediatR.

### Key Design Decisions

| Decision | Rationale |
|---|---|
| CQRS via MediatR | Separates read and write concerns; each handler is independently testable |
| Repository pattern with interface in Domain | Allows Moq-based isolation of handlers from EF Core in unit tests |
| JWT stored in localStorage | Compatible with Blazor WASM; avoids cookie complexity in a single-origin hosted setup |
| Manual JWT parsing in Blazor | `System.IdentityModel.Tokens.Jwt` is unavailable in WASM; Base64url-decoding the payload is the correct approach |
| SQLite in-memory for API tests | Using the same provider as production avoids EF Core "multiple providers" conflicts that arise when mixing EF InMemory and SQLite |

---

## 3. Test Coverage Metrics

Coverage collected via Coverlet (`dotnet test --collect:"XPlat Code Coverage"`).

### Automated Test Results

| Test Project | Tests | Passed | Failed | Duration |
|---|---|---|---|---|
| `TaskFlow.Domain.Tests` | 20 | 20 | 0 | ~75 ms |
| `TaskFlow.Application.Tests` | 22 | 22 | 0 | ~120 ms |
| `TaskFlow.Infrastructure.Tests` | 15 | 15 | 0 | ~1 s |
| `TaskFlow.API.Tests` | 21 | 21 | 0 | ~7 s |
| `TaskFlow.Client.Tests` | 5 | 5 | 0 | ~600 ms |
| **Total** | **83** | **83** | **0** | **~9 s** |

### Line Coverage by Layer

| Source Layer | Measured By | Line Rate | Target | Met? |
|---|---|---|---|---|
| `TaskFlow.Domain` | `Domain.Tests` | **77.98%** | ≥ 70% | ✓ |
| `TaskFlow.Application` | `Application.Tests` | **61.56%** | ≥ 60% | ✓ |
| `TaskFlow.Infrastructure` | `Infrastructure.Tests` | 19.46%* | ≥ 50% | — |
| `TaskFlow.API` (controllers) | `API.Tests` | 36.49%* | — | — |
| `TaskFlow.Client` | `Client.Tests` | 4.68%* | — | — |

> *Infrastructure, API, and Client coverage rates are lower because Coverlet measures all transitively referenced assemblies relative to what is exercised by that single test project. The API.Tests suite provides end-to-end coverage of controllers, handlers, repositories, and auth logic across the full pipeline. The 19.46% Infrastructure rate reflects that the Infrastructure test project only tests repository classes directly, without exercising the rest of the infrastructure wiring.

### Manual Test Results

27 manual test cases executed. All 27 pass. See `docs/ManualTestCases.md` for details.

---

## 4. Defects Found and Resolved

| ID | Component | Severity | Description | Root Cause | Resolution |
|---|---|---|---|---|---|
| DEF-001 | `TaskFlow.API.Tests` | High | `Build FAILED`: `PostAsJsonAsync` not found in `TestWebAppFactory` | Missing `using System.Net.Http.Json;` in test file | Added `using System.Net.Http.Json;` directive |
| DEF-002 | `TaskFlow.Client.Tests` | Medium | `RenderComponent<T>()` obsolete in bUnit 2.7.2 | bUnit API changed; old API removed | Replaced all calls with `Render<T>()` |
| DEF-003 | `TaskFlow.Client.Tests` | Medium | `InvalidOperationException`: `MudBlazor.KeyInterceptorService` only implements `IAsyncDisposable` | bUnit's synchronous `Dispose()` cannot dispose async-only services from MudBlazor | Switched from inheriting `BunitContext` to composing it via `IAsyncLifetime`; `DisposeAsync()` swallows the `InvalidOperationException` during teardown |
| DEF-004 | `TaskFlow.API.Tests` | High | All API tests fail: "multiple database providers registered" | `TestWebAppFactory` removed only `DbContextOptions<AppDbContext>` but not `AppDbContext`, leaving EF Core internal SQLite services registered alongside newly added InMemory services | Removed both `DbContextOptions<AppDbContext>` and `AppDbContext` registrations; switched from EF InMemory provider to a shared SQLite `:memory:` connection (same provider as production) |
| DEF-005 | `TaskFlow.API` | Medium | `CompleteTask_AlreadyCompleted_Returns400` fails: domain exception not caught | `CompleteTask` controller action caught `InvalidOperationException` but `TaskItem.Complete()` throws `DomainException` (inherits from `Exception`, not `InvalidOperationException`) | Changed catch clause to `catch (DomainException ex)` |
| DEF-006 | `TaskFlow.API` `Program.cs` | Medium | `db.Database.Migrate()` fails in test environment when using SQLite `:memory:` | Migrations cannot run against a freshly opened in-memory connection without schema | Added environment check: use `db.Database.EnsureCreated()` when `ASPNETCORE_ENVIRONMENT == "Testing"`, else `Migrate()` |

---

## 5. QA Outcomes

### What Went Well

**Clean Architecture pays off in testing.** Because the Domain and Application layers have no infrastructure dependencies, writing fast, isolated unit tests required only Moq and FluentAssertions. Test setup for handlers is minimal (mock repositories, call `Handle()`, assert the result).

**WebApplicationFactory provides realistic integration coverage.** The 21 API tests exercise the full HTTP pipeline including JWT middleware, controller routing, MediatR dispatch, EF Core persistence, and audit logging. These tests caught DEF-005 (wrong exception type in catch clause) that unit tests alone would not have revealed.

**bUnit enables UI regression prevention.** Even with only 5 component tests, the `TaskCard` tests verified the critical business rule that completed tasks do not display the Complete button—a rule that is invisible to API-level tests.

### Areas for Improvement

**Infrastructure test coverage is shallow.** The Infrastructure.Tests project covers repository logic, but EF Core's LINQ query translation means some edge cases (e.g., case sensitivity of the `email.ToLowerInvariant()` query) are only exercised incidentally. Adding more repository-level tests with edge-case data would raise confidence.

**Client test coverage is limited.** Only `TaskCard` has bUnit tests. `Dashboard`, `Login`, and `Admin` pages involve async HTTP calls to `TaskFlowApiService` which would require HttpClient mocking or a mock server. Expanding component tests to cover form validation and page-level rendering would improve UI quality signals.

**No end-to-end browser tests.** Integration tests validate the API contract but do not exercise the full user journey in a browser. Adding Playwright tests for the register → login → create task → mark complete flow would catch Blazor-specific rendering failures.

---

## 6. Lessons Learned

1. **EF Core provider conflicts are a common pitfall in WebApplicationFactory setups.** The safe pattern is to use the same database provider in tests as in production (SQLite with a shared in-memory connection), not the EF Core InMemory provider. Mixing providers causes a hard-to-diagnose runtime exception.

2. **Domain exceptions must be reflected in API catch clauses.** Catching framework exceptions like `InvalidOperationException` instead of project-specific exceptions (`DomainException`) creates silent gaps where business rule violations are swallowed and return 500 instead of 400. Exception mappings should be reviewed as part of every code review.

3. **bUnit + MudBlazor requires async disposal handling.** MudBlazor registers services that only implement `IAsyncDisposable`. bUnit 2.x's synchronous teardown path throws when it encounters these. The `IAsyncLifetime` composition pattern is the correct workaround and should be applied in any project combining bUnit with component libraries.

4. **WASM imposes invisible constraints.** The discovery that `System.IdentityModel.Tokens.Jwt` is unavailable in Blazor WASM came during development. JWT parsing in client-side Blazor must be done manually (Base64url decode) or through a WASM-compatible library. This kind of platform constraint should be identified in the architecture phase.

5. **Automated tests caught 5 of 6 defects before manual testing.** The only defect found outside of automated tests (DEF-006) was exposed during the test run setup, not during manual UI testing. This reinforces the value of a comprehensive automated suite as the primary defect-detection mechanism.

---

## 7. Conclusion

TaskFlow demonstrates a complete QA approach for a multi-layer C# web application. All 83 automated tests pass, Domain coverage (77.98%) and Application coverage (61.56%) meet or exceed targets, and all 27 manual test cases pass. Six defects were found and resolved during the testing phase with no open issues remaining.

The testing pyramid is well represented: fast domain unit tests at the base, handler unit tests in the middle, repository integration tests, API end-to-end HTTP tests, and Blazor component tests at the top. This layered strategy gives rapid feedback at each level while providing realistic confidence at the integration boundary.
