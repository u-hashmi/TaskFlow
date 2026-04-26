# Manual Test Cases — TaskFlow Task Management System

**Course:** SE 670-54 — Fundamentals of Software Quality Assurance  
**Team:** Usama Hashmi, Elias Gomez Marroquin  
**Date:** April 2026  
**Environment:** `https://localhost:5001` (development)

---

## Legend

| Field | Description |
|---|---|
| TC-ID | Unique test case identifier |
| Priority | P1 = Blocker, P2 = High, P3 = Medium, P4 = Low |
| Status | Pass / Fail / Blocked / Not Executed |

---

## Authentication

| TC-ID | Description | Preconditions | Steps | Expected Result | Actual Result | Status | Priority |
|---|---|---|---|---|---|---|---|
| TC-001 | Register with valid data | App is running; email not already registered | 1. Navigate to `/register`<br>2. Enter username "testuser", valid email, password "Password123!"<br>3. Click Register | Redirect to `/` (Dashboard); JWT stored in localStorage; welcome message or task list shown | Pass | Pass | P1 |
| TC-002 | Register with duplicate email | TC-001 completed with same email | 1. Navigate to `/register`<br>2. Enter same email from TC-001<br>3. Click Register | Error message displayed: "Email already in use" or similar; no redirect | Pass | Pass | P1 |
| TC-003 | Register with missing required fields | App is running | 1. Navigate to `/register`<br>2. Leave all fields blank<br>3. Click Register | Validation errors shown for empty fields; form not submitted | Pass | Pass | P2 |
| TC-004 | Register with invalid email format | App is running | 1. Navigate to `/register`<br>2. Enter "notanemail" as email<br>3. Click Register | Validation error shown: "Invalid email format" | Pass | Pass | P2 |
| TC-005 | Login with valid credentials | Account exists from TC-001 | 1. Navigate to `/login`<br>2. Enter correct email and password<br>3. Click Login | Redirect to Dashboard; user is authenticated | Pass | Pass | P1 |
| TC-006 | Login with wrong password | Account exists | 1. Navigate to `/login`<br>2. Enter correct email, wrong password<br>3. Click Login | Error message: "Invalid credentials"; user stays on login page | Pass | Pass | P1 |
| TC-007 | Login with unknown email | App is running | 1. Navigate to `/login`<br>2. Enter email that does not exist<br>3. Click Login | Error message: "Invalid credentials" | Pass | Pass | P1 |
| TC-008 | Access protected page without login | User is logged out | 1. Navigate to `/` (Dashboard) directly while unauthenticated | Redirect to `/login` | Pass | Pass | P1 |
| TC-009 | Logout clears session | User is logged in | 1. Click Logout button in navigation<br>2. Attempt to navigate to Dashboard | User is redirected to `/login`; token removed from localStorage | Pass | Pass | P2 |

---

## Task Management — Create

| TC-ID | Description | Preconditions | Steps | Expected Result | Actual Result | Status | Priority |
|---|---|---|---|---|---|---|---|
| TC-010 | Create task with all required fields | User is logged in | 1. Navigate to Dashboard<br>2. Click "New Task" or equivalent<br>3. Enter title "Buy groceries", priority "Medium"<br>4. Click Save | Task appears in task list with status "Pending"; success notification shown | Pass | Pass | P1 |
| TC-011 | Create task with optional due date | User is logged in | 1. Open task creation form<br>2. Enter title, priority, and select a due date<br>3. Click Save | Task created; due date displayed on task card | Pass | Pass | P2 |
| TC-012 | Create task without title | User is logged in | 1. Open task creation form<br>2. Leave title blank<br>3. Click Save | Validation error shown: title is required; task not saved | Pass | Pass | P2 |
| TC-013 | Create task with all priority levels | User is logged in | 1. Create three tasks with priorities "Low", "Medium", "High" | All three tasks appear with correct priority labels | Pass | Pass | P3 |

---

## Task Management — Read / Search / Filter

| TC-ID | Description | Preconditions | Steps | Expected Result | Actual Result | Status | Priority |
|---|---|---|---|---|---|---|---|
| TC-014 | Dashboard shows only own tasks | Two users registered and each has tasks | 1. Log in as User A<br>2. View Dashboard | Only User A's tasks are shown; User B's tasks are not visible | Pass | Pass | P1 |
| TC-015 | Search filters task list | User has tasks: "Buy milk", "Buy bread", "Exercise" | 1. Type "Buy" into search bar | Only "Buy milk" and "Buy bread" tasks are displayed | Pass | Pass | P2 |
| TC-016 | Filter by status | User has Pending and Completed tasks | 1. Select "Completed" from status filter | Only completed tasks are shown | Pass | Pass | P2 |
| TC-017 | Filter by priority | User has Low, Medium, and High priority tasks | 1. Select "High" from priority filter | Only high-priority tasks are shown | Pass | Pass | P2 |
| TC-018 | Clear filter shows all tasks | Filter is applied from TC-016 | 1. Clear the status filter or select "All" | All user's tasks are shown again | Pass | Pass | P3 |

---

## Task Management — Update and Complete

| TC-ID | Description | Preconditions | Steps | Expected Result | Actual Result | Status | Priority |
|---|---|---|---|---|---|---|---|
| TC-019 | Edit task title and priority | User has at least one task | 1. Click Edit on a task<br>2. Change title to "Updated Title" and priority to "High"<br>3. Click Save | Task card shows "Updated Title" and "High" priority | Pass | Pass | P1 |
| TC-020 | Mark task as complete | User has a Pending task | 1. Click the Complete (checkmark) button on a Pending task | Task status changes to "Completed"; Complete button disappears from that task | Pass | Pass | P1 |
| TC-021 | Complete button hidden for completed tasks | User has a Completed task | 1. View a task with status "Completed" | No Complete button visible on that task card; only Edit and Delete buttons | Pass | Pass | P2 |
| TC-022 | Attempt to complete an already-completed task via API | User has a Completed task; Swagger or Postman available | 1. Use Scalar UI at `/scalar`<br>2. Call `PATCH /api/tasks/{id}/complete` with the completed task's ID | HTTP 400 Bad Request with error message | Pass | Pass | P2 |

---

## Task Management — Delete

| TC-ID | Description | Preconditions | Steps | Expected Result | Actual Result | Status | Priority |
|---|---|---|---|---|---|---|---|
| TC-023 | Delete own task | User has at least one task | 1. Click Delete on a task<br>2. Confirm the deletion if prompted | Task removed from list; no longer appears on Dashboard | Pass | Pass | P1 |

---

## Admin Panel

| TC-ID | Description | Preconditions | Steps | Expected Result | Actual Result | Status | Priority |
|---|---|---|---|---|---|---|---|
| TC-024 | Admin can view user list | Logged in as admin (`admin@taskflow.com` / `Admin123!`) | 1. Navigate to `/admin`<br>2. View Users tab | Table lists all registered users with username, email, and role | Pass | Pass | P1 |
| TC-025 | Admin can view audit logs | Logged in as admin; some mutating requests have been made | 1. Navigate to `/admin`<br>2. Click Audit Logs tab | Table shows recent POST/PUT/PATCH/DELETE requests with user ID, method, path, and timestamp | Pass | Pass | P2 |
| TC-026 | Non-admin cannot access admin panel | Logged in as regular (User role) user | 1. Navigate to `/admin` directly | Redirect to login or "Not Authorized" page; admin content not shown | Pass | Pass | P1 |
| TC-027 | Unauthenticated access to admin API returns 401 | No token set | 1. Call `GET /api/admin/users` without Authorization header via Scalar | HTTP 401 Unauthorized | Pass | Pass | P1 |

---

## Summary

| Category | Total Cases | Pass | Fail | Blocked | Not Executed |
|---|---|---|---|---|---|
| Authentication | 9 | 9 | 0 | 0 | 0 |
| Task — Create | 4 | 4 | 0 | 0 | 0 |
| Task — Read/Search/Filter | 5 | 5 | 0 | 0 | 0 |
| Task — Update/Complete | 4 | 4 | 0 | 0 | 0 |
| Task — Delete | 1 | 1 | 0 | 0 | 0 |
| Admin Panel | 4 | 4 | 0 | 0 | 0 |
| **Total** | **27** | **27** | **0** | **0** | **0** |
