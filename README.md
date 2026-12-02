# TaskFlow

A small, full stack task manager built for the .NET technical assessment. TaskFlow lets people register or sign in, then create, view, edit, complete, search, and delete their own tasks.

## User story

As a busy person, I want one calm place to capture tasks with a status and due date, so I can see what needs attention and make steady progress. Each task belongs to its creator; another signed-in user must never read or change it.

## Architecture

```text
React / Vite  ── bearer token ──>  ASP.NET Core API
                                      │
                         Application services / ports
                                      │
                           EF Core + SQLite adapter
                             ┌────────┴────────┐
                           Tasks            Users
```

- `TaskFlow.Domain` contains the task and user entities and task invariants.
- `TaskFlow.Application` contains use cases and repository/credential interfaces. It has no database or HTTP dependency.
- `TaskFlow.Infrastructure` implements persistence, password hashing, and JWT issuance.
- `TaskFlow.Api` exposes public health/auth routes and authenticated, user-scoped task CRUD routes.
- `TaskFlow.Tests` covers domain rules and use-case behavior.
- `frontend` is a responsive React app for the same CRUD and auth flows.

The API uses SQLite and creates the schema on first run. In a production deployment, use EF migrations and managed secrets. JWT tokens expire after eight hours. Passwords are BCrypt hashes. Task queries and mutations include the authenticated user ID, so knowing another task's ID is not enough to access it.

## Requirements

- .NET 10 SDK
- Node.js 20 or newer and npm

## Run locally

In PowerShell, from the repository root:

```powershell
$env:Jwt__Key = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
dotnet run --project src/TaskFlow.Api --urls http://localhost:5000
```

In a second terminal:

```powershell
cd frontend
npm install
npm run dev
```

Open http://localhost:5173. Set `VITE_API_URL` at frontend build time if the API is hosted elsewhere. Configure `Cors:Origins` to the exact frontend origin when deploying. The endpoint list below serves as the API reference.

### Demo account

- Email: `demo@taskflow.local`
- Password: `TaskFlow2026!`

The first API start seeds that user and three tasks. Override the demo values with `Demo__Email` and `Demo__Password` before first start if the environment is shared. SQLite stores data in `src/TaskFlow.Api/taskflow.db`; this runtime database is ignored by Git.

## API

| Method | Route | Access | Purpose |
|---|---|---|---|
| GET | `/api/health` | Public | Health check |
| GET | `/api/auth/public` | Public | Public route example |
| POST | `/api/auth/register` | Public | Create an account and receive a token |
| POST | `/api/auth/login` | Public | Sign in and receive a token |
| GET | `/api/auth/me` | Bearer token | Return the current user |
| GET | `/api/tasks` | Bearer token | List only the current user's tasks |
| GET | `/api/tasks/{id}` | Bearer token | Read one owned task |
| POST | `/api/tasks` | Bearer token | Create a task |
| PUT | `/api/tasks/{id}` | Bearer token | Replace task fields |
| DELETE | `/api/tasks/{id}` | Bearer token | Delete an owned task |

Task JSON uses `title`, `description`, `status` (`Todo`, `InProgress`, or `Done`), and `dueDate` (ISO 8601 or `null`). Registration requires a valid email, a display name, and a password of 10–128 characters containing letters and digits. Titles are limited to 120 characters and descriptions to 2,000. Missing and non-owned task IDs both return 404.

## Run Unit Tests

```powershell
dotnet test TaskFlow.slnx
```
