# Analysis Document — TaskFlow Task Management System

**Course:** SE 670-54 — Fundamentals of Software Quality Assurance  
**Team:** Usama Hashmi, Elias Gomez Marroquin  
**Institution:** St. Cloud State University  
**Date:** April 2026  
**Version:** 1.0

---

## Table of Contents

1. [Overview](#1-overview)
2. [Problem Statement](#2-problem-statement)
3. [Goals, Advantages, and Measurement](#3-goals-advantages-and-measurement)
4. [Stakeholders](#4-stakeholders)
5. [Functional Requirements](#5-functional-requirements)
6. [Non-Functional Requirements](#6-non-functional-requirements)
7. [Context Model](#7-context-model)
8. [Data Model](#8-data-model)
9. [Use Case Model](#9-use-case-model)
10. [Major Business Events](#10-major-business-events)
11. [Risks](#11-risks)
12. [Timeline and Deliverables](#12-timeline-and-deliverables)

---

## 1. Overview

RESTful APIs are widely used to support modern applications by enabling communication between client applications and backend services. Task management APIs are commonly used to create, update, retrieve, and delete tasks while ensuring data consistency, security, and reliability. Consider Jira as an example.

This project focuses on applying software quality assurance (SQA) principles to a RESTful Task Management API — **TaskFlow** — by designing and executing a structured testing strategy, including functional, non-functional, and automated API testing techniques.

TaskFlow is a full-stack task management application built with ASP.NET Core 10 Web API and Blazor WebAssembly. It allows authenticated users to manage personal tasks with priority levels, due dates, and status tracking. An administrator role provides oversight via user management and audit logging.

---

## 2. Problem Statement

RESTful APIs evolve rapidly as new endpoints, features, and integrations are added. Without a strong quality assurance process, API changes can introduce defects such as incorrect responses, security vulnerabilities, data inconsistencies, and performance degradation. For example, a small change in the request body or URI of an API has potential to either break or significantly alter its functionality.

The problem addressed in this project is the **lack of a systematic quality assurance and testing framework** for ensuring the correctness, reliability, and robustness of a RESTful Task Management API. This will include unit testing of business logic, integration testing of RESTful API endpoints, and automated regression testing.

---

## 3. Goals, Advantages, and Measurement

### Project Goals

- Design a comprehensive QA and testing plan
- Identify functional and non-functional requirements
- Detect defects early through structured testing
- Improve overall software reliability and usability

### Advantages

- Reduced number of post-release defects
- Improved user satisfaction
- Faster and safer feature releases

### Measurement of Advantages

All measurements are documented based on pre- and post-testing to highlight the significance of testing strategies.

| Metric | Method |
|---|---|
| Defects detected before vs. after testing | Defect log in Final Report |
| Code coverage percentage | Coverlet — `dotnet test --collect:"XPlat Code Coverage"` |
| Pass/fail rate of test cases | Automated test run output + manual test case log |
| Regression defects across iterations | Re-running full test suite after each change |

---

## 4. Stakeholders

| Stakeholder | Role | Interest |
|---|---|---|
| Users | Students, team members, project managers | Reliable task tracking; correct auth and data isolation |
| Customers | Educational institutions or small organizations | Stable, usable product |
| Sponsor | Course instructor | Demonstrated QA process and documentation |
| Project Team | Usama Hashmi, Elias Gomez Marroquin | Meeting QA targets; passing all tests |

---

## 5. Functional Requirements

### 5.1 Authentication

| ID | Requirement |
|---|---|
| FR-01 | The system shall allow a new user to register with a unique email address, username, and password. |
| FR-02 | The system shall reject registration if the email address is already in use (HTTP 409). |
| FR-03 | The system shall validate that required registration fields are not empty. |
| FR-04 | The system shall hash passwords before storing them; plaintext passwords shall never be persisted. |
| FR-05 | The system shall allow a registered user to log in with a valid email and password. |
| FR-06 | The system shall reject login with an incorrect password or unknown email (HTTP 401). |
| FR-07 | On successful login or registration, the system shall issue a JWT access token (TTL: 15 minutes) and a refresh token (TTL: 7 days). |
| FR-08 | The system shall allow a client to obtain a new access token by presenting a valid, unexpired refresh token. |
| FR-09 | The system shall reject a refresh request if the token is invalid or expired (HTTP 401). |

### 5.2 Task Management

| ID | Requirement |
|---|---|
| FR-10 | An authenticated user shall be able to create a task with a title, optional description, priority (Low / Medium / High), and optional due date. |
| FR-11 | The system shall reject task creation if the title is blank. |
| FR-12 | A newly created task shall have status `Pending` by default. |
| FR-13 | An authenticated user shall be able to retrieve a list of their own tasks. |
| FR-14 | The task list shall support filtering by status and priority, and searching by title keyword. |
| FR-15 | An authenticated user shall be able to retrieve the details of a specific task by ID, provided they own it. |
| FR-16 | The system shall return HTTP 403 if a user attempts to access a task they do not own. |
| FR-17 | The system shall return HTTP 404 if a task ID does not exist. |
| FR-18 | An authenticated user shall be able to update the title, description, priority, and due date of a task they own, provided it is not completed. |
| FR-19 | The system shall reject updates to a completed task. |
| FR-20 | An authenticated user shall be able to mark a `Pending` or `InProgress` task as `Completed`. |
| FR-21 | The system shall reject a complete request if the task is already `Completed` (HTTP 400). |
| FR-22 | An authenticated user shall be able to delete a task they own. |

### 5.3 Administration

| ID | Requirement |
|---|---|
| FR-23 | An Admin-role user shall be able to retrieve the list of all registered users. |
| FR-24 | An Admin-role user shall be able to change another user's role (User ↔ Admin). |
| FR-25 | All mutating API requests (POST, PUT, PATCH, DELETE) shall be recorded in an audit log with the user identity, method, path, and timestamp. |
| FR-26 | An Admin-role user shall be able to retrieve the audit log. |
| FR-27 | Non-admin users shall receive HTTP 403 when accessing admin-only endpoints. |
| FR-28 | Unauthenticated requests to protected endpoints shall receive HTTP 401. |

---

## 6. Non-Functional Requirements

| ID | Category | Requirement |
|---|---|---|
| NFR-01 | Security | Passwords shall be stored as BCrypt hashes; no plaintext secrets in the database. |
| NFR-02 | Security | All protected routes shall require a valid JWT Bearer token. |
| NFR-03 | Security | JWT access tokens shall expire after 15 minutes to limit the window of token theft. |
| NFR-04 | Security | Each user's tasks shall be fully isolated; no cross-user data leakage. |
| NFR-05 | Reliability | The automated test suite shall pass with 0 failures on every build. |
| NFR-06 | Maintainability | Domain and Application layers shall have no direct dependency on EF Core or ASP.NET Core. |
| NFR-07 | Testability | Domain layer line coverage shall be ≥ 70%. |
| NFR-08 | Testability | Application layer line coverage shall be ≥ 60%. |
| NFR-09 | Usability | The Blazor client shall redirect unauthenticated users to `/login` when accessing protected pages. |
| NFR-10 | Compatibility | JWT parsing in the Blazor WASM client shall not depend on `System.IdentityModel.Tokens.Jwt` (unavailable in WASM). |

---

## 7. Context Model

### System

**TaskFlow** — RESTful Task Management API with Blazor WebAssembly client.

### Adjacent Systems

| System | Interaction |
|---|---|
| Client Application (Blazor WASM) | Sends HTTP requests; receives JSON responses and JWT tokens |
| Authentication / Authorization Service | Issues and validates JWT tokens (internal — `JwtService`) |
| Database System | SQLite database for task, user, and audit log persistence |

### Incoming Data Flows

- API requests (POST, GET, PUT, PATCH, DELETE) from the client
- JWT Bearer tokens in `Authorization` header
- Registration and login credentials

### Outgoing Data Flows

- JSON responses (task DTOs, user DTOs, auth tokens)
- HTTP status codes (200, 201, 204, 400, 401, 403, 404, 409)
- Error messages

### Out of Scope

- Notification / email service
- Third-party OAuth providers
- Mobile native clients

---

## 8. Data Model

### Entities

**User**

| Field | Type | Notes |
|---|---|---|
| Id | Guid | Primary key |
| Username | string | Display name |
| Email | string | Lowercase-normalized; unique |
| PasswordHash | string | BCrypt hash |
| Role | UserRole | `User` or `Admin` |
| RefreshToken | string? | Current refresh token |
| RefreshTokenExpiry | DateTime? | Expiry of refresh token |
| CreatedAt | DateTime | UTC creation timestamp |

**TaskItem**

| Field | Type | Notes |
|---|---|---|
| Id | Guid | Primary key |
| Title | string | Required; non-empty |
| Description | string? | Optional |
| Status | TaskItemStatus | `Pending`, `InProgress`, `Completed` |
| Priority | TaskPriority | `Low`, `Medium`, `High` |
| DueDate | DateTime? | Optional |
| CreatedAt | DateTime | UTC |
| UpdatedAt | DateTime | UTC; updated on every mutation |
| UserId | Guid | Foreign key → User |

**AuditLog**

| Field | Type | Notes |
|---|---|---|
| Id | Guid | Primary key |
| Action | string | HTTP method (POST, PUT, etc.) |
| EntityType | string | Resource path segment |
| EntityId | string? | Resource ID if applicable |
| UserId | Guid? | Acting user |
| Username | string? | Acting username |
| Timestamp | DateTime | UTC |
| Details | string? | Additional context |

### Enumerations

| Enum | Values |
|---|---|
| `TaskItemStatus` | `Pending`, `InProgress`, `Completed` |
| `TaskPriority` | `Low`, `Medium`, `High` |
| `UserRole` | `User`, `Admin` |

---

## 9. Use Case Model

### Actors

| Actor | Description |
|---|---|
| **User** | An authenticated user who manages their own tasks |
| **Admin** | An authenticated user with the Admin role; manages users and views audit logs |
| **System** | The TaskFlow API — handles validation, persistence, and auth |

### Use Case List

| ID | Use Case | Primary Actor |
|---|---|---|
| UC-01 | Register User | User |
| UC-02 | Login User | User |
| UC-03 | Refresh Token | User |
| UC-04 | Logout | User |
| UC-05 | Create Task | User |
| UC-06 | View Task List | User |
| UC-07 | View Task Details | User |
| UC-08 | Update Task | User |
| UC-09 | Delete Task | User |
| UC-10 | Mark Task Complete | User |
| UC-11 | Search / Filter Tasks | User |
| UC-12 | Manage Users | Admin |
| UC-13 | Change User Role | Admin |
| UC-14 | View Audit Logs | Admin |

---

### UC-01 — Register User

**Actor:** User  
**Precondition:** User is not logged in; email not already registered.

**Main Flow:**
1. User submits username, email, and password.
2. System validates all fields are non-empty and email format is valid.
3. System checks email is not already registered.
4. System hashes the password.
5. System creates a new `User` record with role `User`.
6. System issues a JWT access token and refresh token.
7. System returns tokens and username to the client.

**Alternative Flows:**
- *3a. Email already registered:* System returns HTTP 409 Conflict.
- *2a. Missing/invalid fields:* System returns HTTP 400 with validation errors.

---

### UC-02 — Login User

**Actor:** User  
**Precondition:** User has a registered account.

**Main Flow:**
1. User submits email and password.
2. System looks up the user by email.
3. System verifies the password against the stored BCrypt hash.
4. System issues a new JWT access token and refresh token.
5. System stores the refresh token on the user record.
6. System returns tokens and username to the client.

**Alternative Flows:**
- *2a. Email not found:* System returns HTTP 401.
- *3a. Password mismatch:* System returns HTTP 401.

---

### UC-03 — Refresh Token

**Actor:** User  
**Precondition:** User holds a valid, unexpired refresh token.

**Main Flow:**
1. Client submits the refresh token.
2. System looks up the user by refresh token.
3. System validates the token has not expired.
4. System issues a new access token and a new refresh token.
5. System updates the stored refresh token.
6. System returns new tokens to the client.

**Alternative Flows:**
- *2a. Token not found or expired:* System returns HTTP 401.

---

### UC-05 — Create Task

**Actor:** User  
**Precondition:** User is authenticated.

**Main Flow:**
1. User submits title, optional description, priority, and optional due date.
2. System validates title is non-empty and priority is a valid value.
3. System creates a `TaskItem` with status `Pending`, linked to the authenticated user.
4. System persists the task.
5. System returns the created task DTO with HTTP 201.

**Alternative Flows:**
- *2a. Empty title:* System returns HTTP 400.
- *2b. Invalid priority value:* System returns HTTP 400.

---

### UC-06 — View Task List

**Actor:** User  
**Precondition:** User is authenticated.

**Main Flow:**
1. Client sends a GET request, optionally with `search`, `status`, and `priority` query parameters.
2. System retrieves all tasks belonging to the authenticated user.
3. System applies search and filter criteria.
4. System returns the filtered task list and total count.

---

### UC-07 — View Task Details

**Actor:** User  
**Precondition:** User is authenticated; task exists.

**Main Flow:**
1. Client requests a task by ID.
2. System retrieves the task.
3. System verifies the task belongs to the authenticated user.
4. System returns the task DTO.

**Alternative Flows:**
- *2a. Task not found:* System returns HTTP 404.
- *3a. Task belongs to another user:* System returns HTTP 403.

---

### UC-08 — Update Task

**Actor:** User  
**Precondition:** User is authenticated; task exists and is owned by the user; task is not completed.

**Main Flow:**
1. User submits updated title, description, priority, and due date.
2. System retrieves and verifies ownership.
3. System applies updates.
4. System persists the changes.
5. System returns the updated task DTO.

**Alternative Flows:**
- *2a. Not found / wrong owner:* HTTP 404 or 403.
- *3a. Task is completed:* HTTP 400 — completed tasks cannot be updated.

---

### UC-10 — Mark Task Complete

**Actor:** User  
**Precondition:** User is authenticated; task exists, is owned by the user, and is not already completed.

**Main Flow:**
1. Client sends PATCH request to `/api/tasks/{id}/complete`.
2. System retrieves and verifies ownership.
3. System sets task status to `Completed`.
4. System persists the change.
5. System returns the updated task DTO.

**Alternative Flows:**
- *3a. Task already completed:* System returns HTTP 400.

---

### UC-09 — Delete Task

**Actor:** User  
**Precondition:** User is authenticated; task exists and is owned by the user.

**Main Flow:**
1. Client sends DELETE request.
2. System retrieves and verifies ownership.
3. System deletes the task record.
4. System returns HTTP 204 No Content.

---

### UC-12 — Manage Users

**Actor:** Admin  
**Precondition:** Authenticated user has Admin role.

**Main Flow:**
1. Admin requests the user list via `GET /api/admin/users`.
2. System retrieves all registered users.
3. System returns the user list with usernames, emails, roles, and creation dates.

**Alternative Flows:**
- *Precondition fails — non-admin:* HTTP 403.
- *Precondition fails — unauthenticated:* HTTP 401.

---

### UC-13 — Change User Role

**Actor:** Admin  
**Precondition:** Authenticated user has Admin role; target user exists.

**Main Flow:**
1. Admin submits a new role (`User` or `Admin`) for a target user ID.
2. System retrieves the target user.
3. System updates the role.
4. System returns the updated user DTO.

**Alternative Flows:**
- *Target user not found:* HTTP 400.

---

### UC-14 — View Audit Logs

**Actor:** Admin  
**Precondition:** Authenticated user has Admin role.

**Main Flow:**
1. Admin requests audit logs via `GET /api/admin/audit-logs`.
2. System retrieves paginated log entries ordered by timestamp.
3. System returns log entries with action, path, user, and timestamp.

---

### Create Task — Sequence Diagram

```
User          Blazor Client       API (TasksController)    MediatR     TaskRepository    Database
 |                  |                       |                  |              |               |
 |--submit form---->|                       |                  |              |               |
 |                  |--POST /api/tasks----->|                  |              |               |
 |                  |                       |--Send(CreateCmd)->|              |               |
 |                  |                       |                  |--AddAsync--->|               |
 |                  |                       |                  |              |--INSERT------->|
 |                  |                       |                  |              |<--OK-----------|
 |                  |                       |<--TaskDto--------|              |               |
 |                  |<--HTTP 201 + body-----|                  |              |               |
 |<--task shown-----|                       |                  |              |               |
```

---

## 10. Major Business Events

| Event | System Response |
|---|---|
| User registers an account | Validate input → hash password → persist user → issue tokens |
| User logs into the system | Verify credentials → issue new tokens → store refresh token |
| User creates a task | Validate input → persist task with `Pending` status → return 201 |
| User updates a task | Verify ownership + non-completed status → apply changes → return 200 |
| User marks a task complete | Verify ownership + not already done → set `Completed` → return 200 |
| User deletes a task | Verify ownership → remove record → return 204 |
| Admin changes a user role | Verify admin auth → update role → return updated user |
| Any mutating request occurs | `AuditMiddleware` intercepts → writes `AuditLog` entry after response |

---

## 11. Risks

| Risk | Likelihood | Impact | Mitigation |
|---|---|---|---|
| Incomplete requirements understanding | Medium | High | Iterative review; use cases tied directly to test cases |
| Limited time for test execution | Medium | Medium | Automated suite covers all critical paths; manual testing focuses on UI |
| Tool learning curve (bUnit, WebApplicationFactory) | Medium | Medium | Reference documentation; early spike testing |
| Environmental issues (EF Core provider conflicts in tests) | High | High | Use the same SQLite provider in tests as in production |
| Scope creep | Low | Medium | Fixed feature set defined in use cases; no additional features without team agreement |
| WASM platform constraints | Medium | Medium | Identify incompatible libraries early; use manual JWT parsing in client |

---

## 12. Timeline and Deliverables

### Timeline

| Week | Activity |
|---|---|
| 1 | Topic selection and background research |
| 2 | Requirement analysis and project proposal |
| 3 | Test planning and test case design |
| 4 | Manual testing execution |
| 5 | Automated testing implementation |
| 6 | Defect tracking and regression testing |
| 7 | Final analysis and documentation |

### Deliverables

| Deliverable | Description | Status |
|---|---|---|
| Project Proposal | Initial planning document | Complete |
| Analysis Document | Requirements, use cases, data model | Complete |
| Test Plan | Testing strategy and scope | Complete |
| Test Cases | Manual and automated test cases | Complete |
| Test Reports | Defects and test results | Complete |
| Final Report | Summary of QA outcomes | Complete |
