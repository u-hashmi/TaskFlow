# Design Models — TaskFlow Task Management System

**Course:** SE 670-54 — Fundamentals of Software Quality Assurance  
**Team:** Usama Hashmi, Elias Gomez Marroquin  
**Institution:** St. Cloud State University  
**Date:** April 2026  
**Version:** 1.0

---

## Table of Contents

1. [Clean Architecture Overview](#1-clean-architecture-overview)
2. [Component Diagram](#2-component-diagram)
3. [Domain Class Diagram](#3-domain-class-diagram)
4. [Entity Relationship Diagram](#4-entity-relationship-diagram)
5. [TaskItem State Machine](#5-taskitem-state-machine)
6. [CQRS Request Flow](#6-cqrs-request-flow)
7. [Sequence Diagrams](#7-sequence-diagrams)
   - [User Registration](#71-user-registration)
   - [User Login](#72-user-login)
   - [Token Auto-Refresh](#73-token-auto-refresh)
   - [Create Task](#74-create-task)
   - [Complete Task](#75-complete-task)
8. [Authentication Architecture](#8-authentication-architecture)
9. [Audit Middleware Flow](#9-audit-middleware-flow)

---

## 1. Clean Architecture Overview

TaskFlow follows strict Clean Architecture. Dependencies only point inward — outer layers know about inner layers, never the reverse.

```mermaid
flowchart TD
    Client["🖥️ TaskFlow.Client\nBlazor WebAssembly\nMudBlazor UI"]
    API["🌐 TaskFlow.API\nASP.NET Core 10\nControllers · AuditMiddleware"]
    Infra["🗄️ TaskFlow.Infrastructure\nEF Core + SQLite\nJwtService · BcryptPasswordHasher"]
    App["⚙️ TaskFlow.Application\nMediatR Commands & Queries\nDTOs · Interfaces"]
    Domain["🏛️ TaskFlow.Domain\nEntities · Repository Interfaces\nDomain Exceptions"]

    Client --> API
    API --> Infra
    API --> App
    Infra --> App
    App --> Domain

    style Domain fill:#4a90d9,color:#fff,stroke:#2c5f8a
    style App fill:#7b68ee,color:#fff,stroke:#5a4fcf
    style Infra fill:#e8a838,color:#fff,stroke:#c4861a
    style API fill:#50c878,color:#fff,stroke:#3aaa5a
    style Client fill:#ff7f7f,color:#fff,stroke:#d45f5f
```

**Dependency Rule:** The Domain layer has zero NuGet dependencies. The Application layer depends only on Domain. Infrastructure and API depend on Application but never on each other's internals.

---

## 2. Component Diagram

Ten projects make up the solution — five source projects and five test projects.

```mermaid
flowchart LR
    subgraph Tests["Test Projects"]
        DT["TaskFlow.Domain.Tests\n20 unit tests"]
        AT["TaskFlow.Application.Tests\n32 unit tests"]
        IT["TaskFlow.Infrastructure.Tests\n15 integration tests"]
        ApiT["TaskFlow.API.Tests\n21 integration tests"]
        CT["TaskFlow.Client.Tests\n5 component tests"]
    end

    subgraph Source["Source Projects"]
        D["TaskFlow.Domain"]
        A["TaskFlow.Application"]
        I["TaskFlow.Infrastructure"]
        Api["TaskFlow.API"]
        C["TaskFlow.Client"]
    end

    DT -->|tests| D
    AT -->|tests| A
    AT -->|tests| D
    IT -->|tests| I
    ApiT -->|tests| Api
    CT -->|tests| C

    C -->|HTTP| Api
    Api --> A
    Api --> I
    I --> A
    A --> D
```

---

## 3. Domain Class Diagram

The Domain layer is the heart of the system. All entities use private constructors and static factory methods.

```mermaid
classDiagram
    class User {
        +Guid Id
        +string Username
        +string Email
        +string PasswordHash
        +UserRole Role
        +string? RefreshToken
        +DateTime? RefreshTokenExpiry
        +DateTime CreatedAt
        +Create(username, email, passwordHash, role) User$
        +SetRefreshToken(token, expiry) void
        +RevokeRefreshToken() void
        +ChangeRole(role) void
        +IsRefreshTokenValid(token) bool
    }

    class TaskItem {
        +Guid Id
        +string Title
        +string? Description
        +TaskItemStatus Status
        +TaskPriority Priority
        +DateTime? DueDate
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +Guid UserId
        +Create(title, description, priority, dueDate, userId) TaskItem$
        +Update(title, description, priority, dueDate) void
        +MarkInProgress() void
        +Complete() void
        +EnsureOwnedBy(userId) void
    }

    class AuditLog {
        +Guid Id
        +string Action
        +string EntityType
        +string? EntityId
        +Guid? UserId
        +string? Username
        +DateTime Timestamp
        +string? Details
        +Create(action, entityType, entityId, userId, username, details) AuditLog$
    }

    class UserRole {
        <<enumeration>>
        User
        Admin
    }

    class TaskItemStatus {
        <<enumeration>>
        Pending
        InProgress
        Completed
    }

    class TaskPriority {
        <<enumeration>>
        Low
        Medium
        High
    }

    class IUserRepository {
        <<interface>>
        +GetByIdAsync(id, ct) User?
        +GetByEmailAsync(email, ct) User?
        +GetByRefreshTokenAsync(token, ct) User?
        +GetAllAsync(ct) IReadOnlyList~User~
        +AddAsync(user, ct) void
        +UpdateAsync(user, ct) void
        +ExistsByEmailAsync(email, ct) bool
    }

    class ITaskRepository {
        <<interface>>
        +GetByIdAsync(id, ct) TaskItem?
        +GetByUserIdAsync(userId, search, status, priority, ct) IReadOnlyList~TaskItem~
        +AddAsync(task, ct) void
        +UpdateAsync(task, ct) void
        +DeleteAsync(task, ct) void
    }

    class IAuditLogRepository {
        <<interface>>
        +GetAllAsync(page, pageSize, ct) IReadOnlyList~AuditLog~
        +AddAsync(log, ct) void
    }

    User --> UserRole
    TaskItem --> TaskItemStatus
    TaskItem --> TaskPriority
    User "1" --> "0..*" TaskItem : owns
    IUserRepository ..> User : manages
    ITaskRepository ..> TaskItem : manages
    IAuditLogRepository ..> AuditLog : manages
```

---

## 4. Entity Relationship Diagram

Three tables are persisted in SQLite via EF Core. Enums are stored as strings.

```mermaid
erDiagram
    Users {
        guid Id PK
        varchar Username
        varchar Email UK
        varchar PasswordHash
        varchar Role
        varchar RefreshToken
        datetime RefreshTokenExpiry
        datetime CreatedAt
    }

    Tasks {
        guid Id PK
        varchar Title
        varchar Description
        varchar Status
        varchar Priority
        datetime DueDate
        datetime CreatedAt
        datetime UpdatedAt
        guid UserId FK
    }

    AuditLogs {
        guid Id PK
        varchar Action
        varchar EntityType
        varchar EntityId
        guid UserId
        varchar Username
        datetime Timestamp
        varchar Details
    }

    Users ||--o{ Tasks : "owns"
    Users ||--o{ AuditLogs : "generates"
```

---

## 5. TaskItem State Machine

A `TaskItem` moves through three states. Only forward transitions are allowed; `Complete` is terminal.

```mermaid
stateDiagram-v2
    [*] --> Pending : TaskItem.Create()

    Pending --> InProgress : MarkInProgress()
    Pending --> Completed : Complete()
    InProgress --> Completed : Complete()

    Pending --> Pending : Update() ✓
    InProgress --> InProgress : Update() ✓

    Completed --> Completed : Complete() ✗ throws DomainException
    Completed --> Completed : Update() ✗ throws DomainException

    Completed --> [*]

    note right of Completed
        Terminal state.
        No further mutations allowed.
    end note
```

---

## 6. CQRS Request Flow

Every API request dispatches a MediatR command or query. Controllers never touch repositories directly.

```mermaid
flowchart LR
    HTTP["HTTP Request"]
    MW["JWT Middleware\nAuthentication"]
    Ctrl["Controller\nExtracts UserId\nfrom Claims"]
    Med["MediatR\nIMediator.Send()"]
    Handler["Command or\nQuery Handler"]
    Repo["Repository\nInterface"]
    DB[(SQLite)]
    Audit["AuditMiddleware\nLogs after response"]

    HTTP --> MW --> Ctrl --> Med --> Handler --> Repo --> DB
    DB --> Repo --> Handler --> Med --> Ctrl
    Ctrl -->|"HTTP Response"| Audit

    style Med fill:#7b68ee,color:#fff
    style Handler fill:#7b68ee,color:#fff
```

**Commands** (write operations): `RegisterUserCommand`, `LoginUserCommand`, `RefreshTokenCommand`, `CreateTaskCommand`, `UpdateTaskCommand`, `DeleteTaskCommand`, `CompleteTaskCommand`, `ChangeUserRoleCommand`

**Queries** (read operations): `GetTaskListQuery`, `GetTaskByIdQuery`, `GetUsersQuery`, `GetAuditLogsQuery`

---

## 7. Sequence Diagrams

### 7.1 User Registration

```mermaid
sequenceDiagram
    actor User
    participant Client as Blazor Client
    participant API as AuthController
    participant Handler as RegisterUserCommandHandler
    participant Repo as IUserRepository
    participant JWT as IJwtService
    participant DB as SQLite

    User->>Client: Fill register form
    Client->>API: POST /api/auth/register {username, email, password}
    API->>Handler: Send(RegisterUserCommand)
    Handler->>Repo: ExistsByEmailAsync(email)
    Repo->>DB: SELECT WHERE Email = ?
    DB-->>Repo: false (not found)
    Repo-->>Handler: false
    Handler->>Handler: Hash password (BCrypt)
    Handler->>Handler: User.Create(username, email, hash)
    Handler->>Repo: AddAsync(user)
    Repo->>DB: INSERT INTO Users
    Handler->>JWT: GenerateAccessToken(user)
    JWT-->>Handler: accessToken (15 min)
    Handler->>JWT: GenerateRefreshToken()
    JWT-->>Handler: refreshToken (7 days)
    Handler->>Repo: UpdateAsync(user) — store refresh token
    Handler-->>API: AuthResponse
    API-->>Client: 200 OK {accessToken, refreshToken, username}
    Client->>Client: Store tokens in localStorage
    Client-->>User: Redirect to Dashboard
```

---

### 7.2 User Login

```mermaid
sequenceDiagram
    actor User
    participant Client as Blazor Client
    participant API as AuthController
    participant Handler as LoginUserCommandHandler
    participant Repo as IUserRepository
    participant Hasher as IPasswordHasher
    participant JWT as IJwtService

    User->>Client: Enter email + password
    Client->>API: POST /api/auth/login {email, password}
    API->>Handler: Send(LoginUserCommand)
    Handler->>Repo: GetByEmailAsync(email)
    alt Email not found
        Repo-->>Handler: null
        Handler-->>API: throws UnauthorizedAccessException
        API-->>Client: 401 Unauthorized
        Client-->>User: "Invalid credentials"
    else Email found
        Repo-->>Handler: User
        Handler->>Hasher: Verify(password, hash)
        alt Wrong password
            Hasher-->>Handler: false
            Handler-->>API: throws UnauthorizedAccessException
            API-->>Client: 401 Unauthorized
        else Password correct
            Hasher-->>Handler: true
            Handler->>JWT: GenerateAccessToken(user)
            Handler->>JWT: GenerateRefreshToken()
            Handler->>Repo: UpdateAsync(user)
            Handler-->>API: AuthResponse
            API-->>Client: 200 OK {accessToken, refreshToken}
            Client->>Client: Store tokens in localStorage
            Client-->>User: Redirect to Dashboard
        end
    end
```

---

### 7.3 Token Auto-Refresh

The Blazor client silently refreshes an expired access token before any authenticated request.

```mermaid
sequenceDiagram
    participant Client as JwtAuthStateProvider
    participant LS as localStorage
    participant API as AuthController
    participant Handler as RefreshTokenCommandHandler
    participant Repo as IUserRepository

    Client->>LS: getItem("tf_access")
    LS-->>Client: expiredToken
    Client->>Client: IsExpired(token) → true
    Client->>LS: getItem("tf_refresh")
    LS-->>Client: refreshToken
    Client->>API: POST /api/auth/refresh {refreshToken}
    API->>Handler: Send(RefreshTokenCommand)
    Handler->>Repo: GetByRefreshTokenAsync(token)
    Repo-->>Handler: User
    Handler->>Handler: IsRefreshTokenValid() → true
    Handler->>Handler: GenerateAccessToken + GenerateRefreshToken
    Handler->>Repo: UpdateAsync(user)
    Handler-->>API: AuthResponse
    API-->>Client: 200 OK {newAccessToken, newRefreshToken}
    Client->>LS: setItem("tf_access", newToken)
    Client->>LS: setItem("tf_refresh", newRefresh)
    Client->>Client: NotifyAuthenticationStateChanged()
```

---

### 7.4 Create Task

```mermaid
sequenceDiagram
    actor User
    participant Client as Blazor Client
    participant API as TasksController
    participant MW as JWT Middleware
    participant Handler as CreateTaskCommandHandler
    participant Repo as ITaskRepository
    participant DB as SQLite

    User->>Client: Fill task form (title, priority, due date)
    Client->>API: POST /api/tasks {title, priority, dueDate}\nAuthorization: Bearer <token>
    API->>MW: Validate JWT
    MW-->>API: UserId extracted from claims
    API->>Handler: Send(CreateTaskCommand)
    Handler->>Handler: Enum.Parse(priority)
    alt Invalid priority
        Handler-->>API: throws ArgumentException
        API-->>Client: 400 Bad Request
    else Valid priority
        Handler->>Handler: TaskItem.Create(title, desc, priority, dueDate, userId)
        alt Empty title
            Handler-->>API: throws DomainException
            API-->>Client: 400 Bad Request
        else Valid title
            Handler->>Repo: AddAsync(task)
            Repo->>DB: INSERT INTO Tasks
            Handler-->>API: TaskDto
            API-->>Client: 201 Created {task}
            Client-->>User: Task appears in list
        end
    end
```

---

### 7.5 Complete Task

```mermaid
sequenceDiagram
    actor User
    participant Client as Blazor Client
    participant API as TasksController
    participant Handler as CompleteTaskCommandHandler
    participant Domain as TaskItem
    participant Repo as ITaskRepository

    User->>Client: Click "Complete" on task card
    Client->>API: PATCH /api/tasks/{id}/complete\nAuthorization: Bearer <token>
    API->>Handler: Send(CompleteTaskCommand(taskId, userId))
    Handler->>Repo: GetByIdAsync(taskId)
    alt Task not found
        Repo-->>Handler: null
        Handler-->>API: throws TaskNotFoundException
        API-->>Client: 404 Not Found
    else Task found
        Repo-->>Handler: TaskItem
        Handler->>Domain: EnsureOwnedBy(userId)
        alt Wrong owner
            Domain-->>Handler: throws UnauthorizedTaskAccessException
            Handler-->>API: 403 Forbidden
        else Correct owner
            Handler->>Domain: Complete()
            alt Already completed
                Domain-->>Handler: throws DomainException
                Handler-->>API: 400 Bad Request
            else Success
                Handler->>Repo: UpdateAsync(task)
                Handler-->>API: TaskDto {status: "Completed"}
                API-->>Client: 200 OK
                Client-->>User: Complete button disappears
            end
        end
    end
```

---

## 8. Authentication Architecture

```mermaid
flowchart TD
    subgraph Client["Blazor WASM Client"]
        LP["Login Page"]
        JSP["JwtAuthStateProvider"]
        LS["localStorage\ntf_access · tf_refresh"]
        API_SVC["TaskFlowApiService\nHttpClient"]
    end

    subgraph Server["ASP.NET Core API"]
        JWT_MW["JWT Bearer Middleware\nValidates token on every request"]
        AUTH_CTRL["AuthController\n/api/auth/register\n/api/auth/login\n/api/auth/refresh"]
        TASK_CTRL["TasksController\n[Authorize]"]
        ADMIN_CTRL["AdminController\n[Authorize(Roles=Admin)]"]
        JWT_SVC["JwtService\nGenerates + Signs tokens"]
        HASHER["BcryptPasswordHasher"]
    end

    LP -->|credentials| AUTH_CTRL
    AUTH_CTRL --> JWT_SVC
    AUTH_CTRL --> HASHER
    AUTH_CTRL -->|tokens| JSP
    JSP --> LS
    JSP -->|sets Bearer header| API_SVC
    API_SVC -->|requests| JWT_MW
    JWT_MW --> TASK_CTRL
    JWT_MW --> ADMIN_CTRL

    style LS fill:#f0e68c,stroke:#b8a800
    style JWT_MW fill:#50c878,color:#fff
```

**Token Lifecycle:**
- Access token TTL: **15 minutes** — stored in `localStorage` as `tf_access`
- Refresh token TTL: **7 days** — stored in `localStorage` as `tf_refresh`, also persisted in `Users` table
- JWT payload decoded manually in WASM via Base64url (no `JwtSecurityTokenHandler` — unavailable in Blazor WASM)

---

## 9. Audit Middleware Flow

The `AuditMiddleware` intercepts every mutating request and writes a log entry after the response is sent.

```mermaid
flowchart TD
    REQ["Incoming HTTP Request"]
    CHECK{"Method in\nPOST PUT PATCH DELETE?"}
    NEXT["next middleware / controller"]
    STATUS{"Response status\n>= 500?"}
    EXTRACT["Extract UserId, Username\nfrom JWT Claims"]
    PARSE["Parse path segments\nentityType, entityId"]
    CREATE["AuditLog.Create(\n  action, entityType, entityId,\n  userId, username, details\n)"]
    SAVE["IAuditLogRepository\nAddAsync(log)"]
    SKIP["Skip — no audit entry"]

    REQ --> NEXT
    NEXT --> CHECK
    CHECK -->|No| SKIP
    CHECK -->|Yes| STATUS
    STATUS -->|Yes — server error| SKIP
    STATUS -->|No| EXTRACT --> PARSE --> CREATE --> SAVE
```