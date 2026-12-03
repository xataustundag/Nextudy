---
title: Nextudy Developer Guide
subtitle: Installation, Architecture, Maintenance and Extension
header: Nextudy Developer Guide
institution:
  - Cleveland State University
  - Course Project
  - CIS 434 / CIS 534 / EEC 521 — Software Engineering, Fall 2026
cover:
  - Version 1.0 — December 3, 2026
  - "Team: Ata Yigit Uzay Ustundag (CSU ID 2746300) · Umut Mert Kutlu (CSU ID 2949341)"
  - Repository: github.com/xataustundag/Nextudy
  - "Applies to: ASP.NET Core MVC on .NET 10, Entity Framework Core 10, PostgreSQL 17"
note: Editable source&#58; Documentation/source/Developer_Guide.md. Rebuild with Documentation/build (npm run build).
---

## Technical Overview

Nextudy is a server-rendered web application that helps university students organize study sessions, academic tasks, exams, assignments and personal events. It is a single ASP.NET Core MVC project (`Nextudy/`) backed by a PostgreSQL database and accompanied by an xUnit test project (`Nextudy.Tests/`).

The application is designed to run **entirely on one computer** for demonstrations and functional testing:

* The web server (Kestrel) listens on `http://localhost` only.
* PostgreSQL runs in a Docker container whose port is bound to `127.0.0.1`, or in an existing local PostgreSQL installation.
* All CSS, JavaScript, fonts and images are served from `Nextudy/wwwroot`; a Content-Security-Policy header blocks external resources.
* There is no e-mail, SMS, push, OAuth, analytics or external API integration. Reminders are in-app notifications.

The main functional areas are accounts (ASP.NET Core Identity), a dashboard, study sessions (create, search, join, withdraw, edit, cancel, delete), academic tasks, a monthly calendar with personal events, in-app notifications, and a user profile. A "LocalDemo" environment adds fictional demo accounts, idempotent demo data seeding and a guarded reset command.

This guide describes the code exactly as it exists in the repository at the time of writing. File paths are relative to the repository root.

## Technology Stack and Dependency Versions

The versions below are taken from `Nextudy/Nextudy.csproj`, `Nextudy.Tests/Nextudy.Tests.csproj`, `compose.yaml` and the machine used for verification.

| Component | Version | Source |
|---|---|---|
| .NET SDK / target framework | SDK 10.0.302, `net10.0` | `dotnet --version`, `Nextudy.csproj` |
| ASP.NET Core MVC + Razor views | 10.0 (shared framework) | `Microsoft.NET.Sdk.Web` |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 10.0.15 | `Nextudy.csproj` |
| Microsoft.EntityFrameworkCore.Design | 10.0.15 (design time only) | `Nextudy.csproj` |
| Npgsql.EntityFrameworkCore.PostgreSQL | 10.0.4 | `Nextudy.csproj` |
| PostgreSQL | 17 (`postgres:17.12-alpine` image) | `compose.yaml` |
| Docker / Docker Compose | Docker 29.6.1 with Compose v2 (verification machine) | `docker --version` |
| dotnet-ef (global tool, optional) | 10.0.15 | `dotnet tool list -g` |
| jQuery / jQuery Validation / Unobtrusive | bundled minified copies with licenses | `Nextudy/wwwroot/lib/` |
| Fonts | DM Sans, Manrope (SIL Open Font License) | `Nextudy/wwwroot/lib/fonts/` |
| xUnit | 2.9.3 | `Nextudy.Tests.csproj` |
| xunit.runner.visualstudio | 3.1.5 | `Nextudy.Tests.csproj` |
| Microsoft.NET.Test.Sdk | 18.0.1 | `Nextudy.Tests.csproj` |
| Microsoft.AspNetCore.Mvc.Testing | 10.0.15 | `Nextudy.Tests.csproj` |

Front-end code is plain HTML (Razor), CSS (`wwwroot/css/site.css`) and vanilla JavaScript (`wwwroot/js/site.js`). There is no front-end build step and no npm dependency for the application itself. (The `Documentation/build` folder uses Node.js only to produce the PDF documents.)

## System Requirements

| Requirement | Details |
|---|---|
| Operating system | macOS, Linux, or Windows 10/11. The shell scripts were executed on macOS; the PowerShell scripts were written to mirror them but **have not been executed** (no PowerShell on the verification machine). |
| .NET SDK | 10.0.x — https://dotnet.microsoft.com/download/dotnet/10.0 |
| Database | Docker Desktop (recommended), or a local PostgreSQL server (14 or later should work; 17 was used) |
| Browser | Current Chrome, Edge, Firefox or Safari |
| Internet | Only for the first setup: NuGet restore and the PostgreSQL image download |
| Free ports | 5433 for PostgreSQL (configurable), 5000 for the web app (falls back automatically if busy) |

## Development Environment Setup

1. Install the .NET 10 SDK and verify it with `dotnet --version`.
2. Install Docker Desktop and start it (on Windows enable the WSL 2 backend). Alternatively, install PostgreSQL locally (see Section 5.3).
3. Clone the repository:

   ```bash
   git clone https://github.com/xataustundag/Nextudy.git
   cd Nextudy
   ```

4. Optional IDE: JetBrains Rider or Visual Studio 2022+ (open `Nextudy.sln`), or VS Code with the C# Dev Kit.
5. Optional tooling for schema changes: `dotnet tool install -g dotnet-ef --version 10.0.15`.
6. Run the setup script once (Section 7). It creates the `.env` file, the database, the schema and the demo data.

For IDE debugging, select the `LocalDemo` launch profile in `Nextudy/Properties/launchSettings.json` and provide the connection string through user secrets (the project has `UserSecretsId` `nextudy-local-demo-5f1c2a7e`):

```bash
cd Nextudy
dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Host=localhost;Port=5433;Database=nextudy_local;Username=nextudy_demo;Password=<value from .env>"
```

## PostgreSQL Configuration

### Configuration Variables

All local settings live in `.env` at the repository root. The file is git-ignored; the committed template is `.env.example`. `setup-local.sh` creates `.env` and replaces the placeholder password with a random value.

| Variable | Default | Meaning |
|---|---|---|
| `NEXTUDY_USE_DOCKER` | `true` | `false` uses an existing local PostgreSQL server |
| `NEXTUDY_DB_HOST` | `localhost` | Must be a loopback address for the demo reset to be allowed |
| `NEXTUDY_DB_PORT` | `5433` | Host port (avoids a local PostgreSQL on 5432) |
| `NEXTUDY_DB_NAME` | `nextudy_local` | Dedicated demo database |
| `NEXTUDY_DB_USER` | `nextudy_demo` | Database role |
| `NEXTUDY_DB_PASSWORD` | random | Generated by setup; local use only |
| `NEXTUDY_TEST_DB_NAME` | `nextudy_test` | Separate database for destructive integration tests |
| `NEXTUDY_APP_PORT` | `5000` | Preferred web port |

The scripts (`scripts/common.sh`, function `load_env`) export:

```bash
ASPNETCORE_ENVIRONMENT=LocalDemo
ConnectionStrings__DefaultConnection="Host=$NEXTUDY_DB_HOST;Port=$NEXTUDY_DB_PORT;Database=$NEXTUDY_DB_NAME;Username=$NEXTUDY_DB_USER;Password=$NEXTUDY_DB_PASSWORD"
```

No connection string or password is stored in any tracked `appsettings*.json` file. `Program.cs` throws an `InvalidOperationException` with setup instructions when `ConnectionStrings:DefaultConnection` is missing.

### Databases

| Database | Purpose | Created by |
|---|---|---|
| `nextudy_local` | Demo and manual testing | Docker image (`POSTGRES_DB`) or manually |
| `nextudy_test` | Automated integration tests; dropped and recreated on every test run | `database/init/01-create-test-database.sh` (first container start) or manually |

### Using a Local PostgreSQL Instead of Docker

```sql
CREATE ROLE nextudy_demo LOGIN PASSWORD 'choose-a-local-password';
CREATE DATABASE nextudy_local OWNER nextudy_demo;
CREATE DATABASE nextudy_test  OWNER nextudy_demo;   -- only for integration tests
```

Then set `NEXTUDY_USE_DOCKER=false`, the correct `NEXTUDY_DB_PORT` and `NEXTUDY_DB_PASSWORD` in `.env`, and run `./setup-local.sh`. This path is documented but was not executed end-to-end during verification.

## Docker Configuration

`compose.yaml` defines one service:

| Setting | Value |
|---|---|
| Compose project | `nextudy` |
| Service / container | `db` / `nextudy-postgres` |
| Image | `postgres:17.12-alpine` |
| Port | `127.0.0.1:${NEXTUDY_DB_PORT:-5433}:5432` (loopback only) |
| Volume | named volume `nextudy_pgdata` (data survives container restarts) |
| Init scripts | `./database/init` mounted read-only at `/docker-entrypoint-initdb.d` |
| Health check | `pg_isready` every 3 s, 20 retries |
| Restart policy | `unless-stopped` |

Useful commands (run from the repository root):

```bash
docker compose --env-file .env up -d db      # start PostgreSQL
docker compose --env-file .env ps            # status / health
docker compose --env-file .env stop db       # stop, keep data
docker compose --env-file .env down -v       # DESTRUCTIVE: removes container AND data volume
```

No project script runs `down -v`; it is listed only for a complete manual clean-up.

## Installation Instructions

### macOS / Linux

```bash
cd Nextudy                # repository root (contains Nextudy.sln)
./setup-local.sh
```

`setup-local.sh` performs these steps and stops with an `ERROR:` message if any of them fails:

1. Checks that the .NET 10 SDK and Docker are installed and Docker is running.
2. Creates `.env` from `.env.example` with a random password (an existing `.env` is kept).
3. Runs `dotnet restore`.
4. Starts `nextudy-postgres` and waits for the health check.
5. Builds the application.
6. Applies EF Core migrations (`dotnet run -- db migrate`).
7. Seeds the demo data (`db seed`, idempotent).

### Windows (PowerShell)

```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\setup-local.ps1
.\start-local.ps1
```

The `.ps1` scripts mirror the bash scripts but were not executed during verification.

## Build Instructions

```bash
dotnet restore Nextudy.sln
dotnet build Nextudy.sln            # Debug build: Nextudy/bin/Debug/net10.0/Nextudy.dll
dotnet build Nextudy.sln -c Release
```

Verified result on December 3, 2026: `Build succeeded. 0 Warning(s) 0 Error(s)`.

## Local Startup Commands

| Command | Effect |
|---|---|
| `./start-local.sh` | Starts PostgreSQL if needed, builds, starts the app in the background, waits until `/Account/Login` responds, prints the URL and demo accounts. Log: `.nextudy/app.log`. |
| `./start-local.sh --foreground` | Same, but runs in the terminal (Ctrl+C stops). |
| `./stop-local.sh` | Stops the app process recorded in `.nextudy/app.pid` and the `nextudy-postgres` container. Data is kept. |
| `./stop-local.sh --keep-db` | Stops only the app. |
| `./reset-demo.sh` | Clears and reseeds the demo database after typing `RESET` (`--confirm` skips the prompt). |

**Application URL.** The preferred URL is `http://localhost:5000`. On macOS, port 5000 is usually occupied by the AirPlay Receiver, so `start-local.sh` selects the next free port and prints it; on the verification machine this was **`http://localhost:5050`**.

**Manual start without scripts** (macOS/Linux):

```bash
docker compose --env-file .env up -d db
set -a; . ./.env; set +a
export ASPNETCORE_ENVIRONMENT=LocalDemo
export ConnectionStrings__DefaultConnection="Host=localhost;Port=$NEXTUDY_DB_PORT;Database=$NEXTUDY_DB_NAME;Username=$NEXTUDY_DB_USER;Password=$NEXTUDY_DB_PASSWORD"
cd Nextudy
dotnet run --no-launch-profile --urls http://localhost:5050
```

## Project Folder Structure

```text
Nextudy/                                 repository root
├── Nextudy.sln                          solution (web app + tests)
├── Nextudy/                             ASP.NET Core MVC application
│   ├── Program.cs                       DI, Identity, cookies, security headers, routing, "db" commands
│   ├── Nextudy.csproj                   package references
│   ├── appsettings.json                 safe defaults (demo disabled, no auto-migrate)
│   ├── appsettings.Development.json     auto-migrate on start
│   ├── appsettings.LocalDemo.json       demo enabled, seeding, demo password, expected DB name
│   ├── Properties/launchSettings.json   LocalDemo (port 5000) and Development (port 5023) profiles
│   ├── Controllers/                     8 controllers (Section 12)
│   ├── Models/                          EF Core entities and enums (Section 13)
│   ├── ViewModels/                      form and page models with validation attributes
│   ├── Services/                        StudySessionService, NotificationService, SessionQueries
│   ├── Data/                            ApplicationDbContext, DemoDataSeeder, DatabaseMaintenance,
│   │                                    DemoOptions, DesignTimeDbContextFactory, Migrations/
│   ├── Infrastructure/                  LocalTime, DateAfterAttribute, Display, Icons, NextudyPage,
│   │                                    NotificationBellViewComponent, ClaimsPrincipalExtensions
│   ├── Views/                           Razor views per controller + Shared layouts and partials
│   ├── wwwroot/                         css/site.css, js/site.js, images/, favicon.svg, lib/
│   └── Prototype Views/                 design-phase mock-ups (not served at runtime)
├── Nextudy.Tests/                       xUnit unit + integration tests
├── database/
│   ├── init/01-create-test-database.sh  Docker first-start script (creates nextudy_test)
│   ├── schema/nextudy_schema.sql        idempotent schema script generated from EF migrations
│   └── demo-data/nextudy_demo_data.sql  snapshot of the seeded fictional demo data
├── Documentation/                       PDFs, Markdown sources, screenshots, PDF build tool
├── scripts/common.sh, common.ps1        shared helpers for the scripts below
├── setup-local / start-local / stop-local / reset-demo (.sh and .ps1)
├── compose.yaml                         PostgreSQL container definition
├── .env.example                         configuration template (copy to .env)
├── README.md, DEMO_GUIDE.md, LOCAL_TEST_REPORT.md, RUN_ON_ANOTHER_DEVICE.md
└── index.html, Ideas.md                 early landing-page draft and idea notes (not part of the app)
```

Size of the implementation (excluding generated migrations): about 2,800 lines of C# in `Nextudy/`, 1,400 lines of Razor views, and 1,100 lines of CSS, JavaScript and test code combined with the test project.

## MVC Architecture

Nextudy follows the classic ASP.NET Core Model-View-Controller pattern with a thin service layer for business rules that must be shared or executed atomically.

```mermaid
%% caption: Layered MVC architecture of Nextudy
flowchart TB
    B["Web browser<br/>HTML forms + site.js"] -->|"HTTP GET / POST<br/>(antiforgery token)"| K["Kestrel on http://localhost<br/>Program.cs middleware pipeline"]
    K --> MW["Security headers · Static files · Routing<br/>Authentication · Authorization"]
    MW --> C["Controllers<br/>Home · Account · Dashboard · StudySessions<br/>Tasks · Calendar · Notifications · Profile"]
    C --> VM["ViewModels<br/>validation attributes"]
    C --> S["Services<br/>StudySessionService · NotificationService · SessionQueries"]
    C --> DB["ApplicationDbContext<br/>(EF Core, Identity stores)"]
    S --> DB
    DB -->|"Npgsql, parameterized SQL"| PG[("PostgreSQL 17<br/>nextudy_local")]
    C --> V["Razor Views + _Layout<br/>NotificationBell view component"]
    V -->|HTML| B
```

**Request flow.** The browser sends a request; middleware in `Program.cs` adds security headers, serves static files, resolves the route and authenticates the cookie. The controller (most are decorated with `[Authorize]`) validates input through view-model attributes, calls a service or queries `ApplicationDbContext` directly, and returns a Razor view or a redirect. Success and error messages are passed across redirects through `TempData["Success"]` / `TempData["Error"]` and rendered by `Views/Shared/_Alerts.cshtml`.

**Model layer.** Entities in `Models/` are mapped by EF Core; `ViewModels/` hold form input and page data so entities are never bound directly from forms (prevents over-posting).

**View layer.** All views inherit `Infrastructure/NextudyPage<TModel>` (configured in `Views/_ViewImports.cshtml`), which exposes the current time from the injected `TimeProvider`. `_Layout.cshtml` is used for application pages and `_AuthLayout.cshtml` for login/registration.

### Example: Joining a Study Session

```mermaid
%% caption: Sequence of a "Join Session" request
sequenceDiagram
    actor U as Student
    participant C as StudySessionsController.Join
    participant S as StudySessionService.JoinAsync
    participant D as PostgreSQL
    participant N as NotificationService
    U->>C: POST /StudySessions/Join/{id} + antiforgery token
    C->>S: JoinAsync(id, userId)
    S->>D: BEGIN then SELECT session row FOR UPDATE (row lock)
    S->>S: check cancelled / ended / started / already joined / full
    S->>D: INSERT participant row, then COMMIT
    S->>N: CreateIfMissingAsync(organizer, "New participant")
    S-->>C: JoinResult.Joined
    C-->>U: 302 redirect to Details with TempData message
```

## Controllers and Their Responsibilities

All controllers are in `Nextudy/Controllers/`. Every POST action is protected by the global `AutoValidateAntiforgeryTokenAttribute` filter registered in `Program.cs`.

| Controller | Authorization | Actions (HTTP verb) | Responsibility |
|---|---|---|---|
| `HomeController` | anonymous | `Index`, `About`, `HowItWorks`, `Rules`, `Privacy`, `Contact` (GET); `Error`; `StatusCodePage` (route `Home/StatusCode/{code}`) | Public pages and friendly error pages (400/403/404/500/503) |
| `AccountController` | mixed | `Login` (GET/POST), `DemoLogin` (POST, LocalDemo only), `Register` (GET/POST), `Logout` (POST, `[Authorize]`), `AccessDenied` (GET) | Identity sign-in, registration, sign-out |
| `DashboardController` | `[Authorize]` | `Index` (GET) | Aggregates sessions, tasks, exams, assignments, reminders and statistics for the signed-in user |
| `StudySessionsController` | `[Authorize]` | `Index`, `Mine`, `Details`, `Create`, `Edit`, `Delete` (GET); `Create`, `Edit`, `Join`, `Leave`, `Cancel`, `Delete`→`DeleteConfirmed` (POST) | Browse/search/filter, CRUD, join/withdraw, organizer-only edit/cancel/delete |
| `TasksController` | `[Authorize]` | `Index(filter)`, `Create`, `Edit` (GET); `Create`, `Edit`, `SetStatus`, `Delete` (POST) | Private academic tasks; filters `all`, `pending`, `overdue`, `completed` |
| `CalendarController` | `[Authorize]` | `Index(year, month)`, `Event(id)`, `CreateEvent(date, type)`, `EditEvent(id)` (GET); `CreateEvent`, `EditEvent`, `DeleteEvent` (POST) | Monthly grid and agenda combining events, task deadlines and sessions; event CRUD |
| `NotificationsController` | `[Authorize]` | `Index(filter)` (GET); `Open`, `MarkRead`, `MarkAllRead` (POST) | In-app notification list, read state |
| `ProfileController` | `[Authorize]` | `Index` (GET/POST); `ChangePassword` (POST) | Edit name/major, view statistics, change password |

**Ownership checks.** Tasks and calendar events are always loaded with `UserId == currentUser`, so another user's record returns **404**. Sessions can be viewed by every signed-in student, but `Edit`, `Cancel` and `Delete` return **403 Forbid** unless the current user is the organizer.

## Models and Their Properties

All entities are in `Nextudy/Models/`. Timestamps are `DateTime` values in UTC, stored as PostgreSQL `timestamp with time zone`.

### ApplicationUser (extends IdentityUser)

| Property | Type | Rules |
|---|---|---|
| `Id`, `Email`, `UserName`, `PasswordHash`, … | Identity columns | e-mail unique (`RequireUniqueEmail`) |
| `FullName` | string | required, max 100 |
| `Major` | string? | max 100 |
| `CreatedAtUtc` | DateTime | default `UtcNow` |
| `OrganizedSessions`, `SessionParticipations`, `Tasks`, `CalendarEvents`, `Notifications` | navigation collections | |
| `FirstName`, `Initials` | computed (not mapped) | |

### StudySession

| Property | Type | Rules |
|---|---|---|
| `Id` | int | primary key (identity) |
| `Title` | string | required, max 120 (form: 3–120) |
| `Description` | string? | max 2000 |
| `Subject` | string | required, max 100, indexed |
| `CourseCode` | string? | max 20 |
| `Location` | string | required, max 150 |
| `StartTimeUtc`, `EndTimeUtc` | DateTime | check constraint `EndTimeUtc > StartTimeUtc`; start indexed |
| `MaxParticipants` | int | check constraint 2–50, includes organizer |
| `Status` | `SessionStatus` | stored as string: `Scheduled` or `Cancelled` |
| `OrganizerId` | string | FK → `AspNetUsers.Id`, cascade delete |
| `CreatedAtUtc`, `UpdatedAtUtc` | DateTime / DateTime? | |
| `Participants` | collection of `SessionParticipant` | |

The displayed status (`SessionDisplayStatus`: Open, Full, InProgress, Completed, Cancelled) is **computed** by `StudySessionService.GetDisplayStatus` from the stored status, the times and the participant count; it is never stored.

### SessionParticipant (join entity)

| Property | Type | Rules |
|---|---|---|
| `StudySessionId` | int | part of composite PK; FK → `StudySessions`, cascade |
| `UserId` | string | part of composite PK; FK → `AspNetUsers`, cascade; indexed |
| `JoinedAtUtc` | DateTime | |

### AcademicTask

| Property | Type | Rules |
|---|---|---|
| `Id` | int | PK |
| `UserId` | string | FK → `AspNetUsers`, cascade |
| `Title` | string | required, max 150 |
| `Description` | string? | max 2000 |
| `Course` | string? | max 100 |
| `DueDateUtc` | DateTime | index (`UserId`, `DueDateUtc`) |
| `Priority` | `TaskPriority` | stored as string: Low, Medium, High |
| `IsCompleted`, `CompletedAtUtc` | bool, DateTime? | |
| `CreatedAtUtc`, `UpdatedAtUtc` | DateTime, DateTime? | |

`GetStatus(nowUtc)` returns `Completed`, `Overdue` (not completed and deadline passed) or `Pending`. Only completion is stored.

### CalendarEvent

| Property | Type | Rules |
|---|---|---|
| `Id` | int | PK |
| `UserId` | string | FK → `AspNetUsers`, cascade |
| `Title` | string | required, max 150 |
| `Description` | string? | max 2000 |
| `Course` | string? | max 100 |
| `Location` | string? | max 150 |
| `EventType` | `CalendarEventType` | stored as string: Exam, Assignment, Class, Personal, Other |
| `StartTimeUtc` | DateTime | index (`UserId`, `StartTimeUtc`) |
| `EndTimeUtc` | DateTime? | must be after start (form validation) |
| `CreatedAtUtc`, `UpdatedAtUtc` | DateTime, DateTime? | |

Exams and assignment deadlines are `CalendarEvent` rows with `EventType = Exam | Assignment`; there are no separate exam or assignment tables.

### Notification

| Property | Type | Rules |
|---|---|---|
| `Id` | int | PK |
| `UserId` | string | FK → `AspNetUsers`, cascade |
| `Type` | `NotificationType` | stored as string: SessionReminder, ExamReminder, AssignmentReminder, TaskDueSoon, TaskOverdue, SessionJoined, SessionCancelled, EventReminder |
| `Title` | string | required, max 150 |
| `Message` | string | required, max 500 |
| `Link` | string? | relative in-app URL, max 300 |
| `DedupKey` | string | required, max 200; unique together with `UserId` |
| `IsRead`, `ReadAtUtc` | bool, DateTime? | index (`UserId`, `IsRead`) |
| `CreatedAtUtc` | DateTime | |

### AppMetadata

Key/value table (`Key` PK, max 100; `Value` max 500; `UpdatedAtUtc`). The demo seeder writes `environment = LocalDemo` and `demo-seeded-at-utc`. The reset command requires this marker before it truncates anything.

### ErrorViewModel

Not persisted. Carries `StatusCode`, `Title`, `Message` and `RequestId` to `Views/Shared/Error.cshtml`.

## Services and Business Logic

### StudySessionService (`Services/StudySessionService.cs`)

| Member | Behavior |
|---|---|
| `MinCapacity = 2`, `MaxCapacity = 50` | Capacity limits used by validation and the database check constraint |
| `GetDisplayStatus(session, count, now)` | Cancelled → Completed (ended) → InProgress (started) → Full (count ≥ max) → Open |
| `IsJoiningOpen(session, now)` | Scheduled and not yet started |
| `JoinAsync(sessionId, userId)` | Opens a transaction, locks the session row with `SELECT … FOR UPDATE`, rejects cancelled / ended / started / duplicate / full, inserts the participant, commits, then notifies the organizer ("New participant"). Returns a `JoinResult`. A unique-key violation from a parallel duplicate request is mapped to `AlreadyJoined`. |
| `LeaveAsync(sessionId, userId)` | Organizer cannot leave (must cancel); ended sessions cannot be left; otherwise removes the participant row. Returns a `LeaveResult`. |
| `CreateAsync(session)` | Sets status `Scheduled` and adds the organizer as the first participant |
| `CancelAsync(session)` | Sets status `Cancelled` and sends a "Session cancelled" notification to every other participant |
| `JoinMessage`, `LeaveMessage` | User-facing messages for each result |

### NotificationService (`Services/NotificationService.cs`)

`SyncRemindersAsync(userId)` builds reminder candidates from the user's real data and inserts only those whose `DedupKey` does not yet exist:

| Reminder | Window | Dedup key pattern |
|---|---|---|
| Joined/organized session starts soon | 24 hours | `session-reminder:{id}:{startTicks}` |
| Exam | 3 days | `event-reminder:{id}:{startTicks}` |
| Assignment due | 3 days | same pattern |
| Other calendar event | 24 hours | same pattern |
| Task due soon | 24 hours | `task-due:{id}:{dueTicks}` |
| Task overdue | after deadline, not completed | `task-overdue:{id}:{dueTicks}` |

Because the key contains the start/due time, editing a date produces a fresh reminder. A concurrent insert that violates the unique index is caught and ignored. `CreateIfMissingAsync` is used for event-driven notifications (join, cancel). Synchronization is triggered by `NotificationBellViewComponent`, which is rendered in the navigation bar of every signed-in page; there is no background scheduler.

### SessionQueries (`Services/SessionQueries.cs`)

Extension method `ToCardsAsync` projects a session query into `SessionCardViewModel` objects. Participant counts and the "joined" flag are computed by the database in one query.

## Database Context

`Data/ApplicationDbContext.cs` derives from `IdentityDbContext<ApplicationUser>` and exposes `StudySessions`, `SessionParticipants`, `AcademicTasks`, `CalendarEvents`, `Notifications` and `AppMetadata`. `OnModelCreating` configures:

* relationships and cascade deletes (all owned data is deleted with its user; participants are deleted with their session);
* enum-to-string conversions (`Status`, `Priority`, `EventType`, `Type`);
* indexes listed in Section 13;
* check constraints `CK_StudySessions_EndAfterStart` and `CK_StudySessions_MaxParticipants`;
* the composite key of `SessionParticipants` and the unique index (`UserId`, `DedupKey`) on `Notifications`.

`Data/DesignTimeDbContextFactory.cs` lets `dotnet ef` create the context without starting the web host; it uses `ConnectionStrings__DefaultConnection` if set, otherwise a placeholder (migration generation does not connect).

## Database Schema

The schema is created by a single EF Core migration, `Data/Migrations/20261202144503_InitialCreate.cs`. It contains 14 tables:

| Table | Origin | Primary key |
|---|---|---|
| `AspNetUsers` | Identity + `ApplicationUser` columns (`FullName`, `Major`, `CreatedAtUtc`) | `Id` (text) |
| `AspNetRoles`, `AspNetRoleClaims`, `AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserRoles`, `AspNetUserTokens` | ASP.NET Core Identity (roles are not used by the app) | Identity defaults |
| `StudySessions` | `StudySession` | `Id` (integer identity) |
| `SessionParticipants` | `SessionParticipant` | (`StudySessionId`, `UserId`) |
| `AcademicTasks` | `AcademicTask` | `Id` |
| `CalendarEvents` | `CalendarEvent` | `Id` |
| `Notifications` | `Notification` | `Id` |
| `AppMetadata` | `AppMetadata` | `Key` |
| `__EFMigrationsHistory` | EF Core bookkeeping | `MigrationId` |

The complete DDL is available as `database/schema/nextudy_schema.sql`.

## Primary and Foreign Keys

| Table | Primary key | Foreign keys (on delete) |
|---|---|---|
| `StudySessions` | `Id` | `OrganizerId` → `AspNetUsers.Id` (CASCADE) |
| `SessionParticipants` | `StudySessionId` + `UserId` | `StudySessionId` → `StudySessions.Id` (CASCADE); `UserId` → `AspNetUsers.Id` (CASCADE) |
| `AcademicTasks` | `Id` | `UserId` → `AspNetUsers.Id` (CASCADE) |
| `CalendarEvents` | `Id` | `UserId` → `AspNetUsers.Id` (CASCADE) |
| `Notifications` | `Id` | `UserId` → `AspNetUsers.Id` (CASCADE) |
| `AppMetadata` | `Key` | — |

Additional unique and check constraints: `IX_Notifications_UserId_DedupKey` (unique), `CK_StudySessions_EndAfterStart`, `CK_StudySessions_MaxParticipants` (2–50), Identity's unique `UserNameIndex`.

## Entity Relationships

```mermaid
%% caption: Entity relationship diagram (application tables; Identity role tables omitted)
erDiagram
    AspNetUsers ||--o{ StudySessions : "organizes (OrganizerId)"
    AspNetUsers ||--o{ SessionParticipants : "participates (UserId)"
    StudySessions ||--o{ SessionParticipants : "has (StudySessionId)"
    AspNetUsers ||--o{ AcademicTasks : owns
    AspNetUsers ||--o{ CalendarEvents : owns
    AspNetUsers ||--o{ Notifications : receives
    AspNetUsers {
        text Id PK
        varchar Email UK
        varchar FullName
        varchar Major
        text PasswordHash
        timestamptz CreatedAtUtc
    }
    StudySessions {
        int Id PK
        text OrganizerId FK
        varchar Title
        varchar Subject
        varchar CourseCode
        varchar Location
        timestamptz StartTimeUtc
        timestamptz EndTimeUtc
        int MaxParticipants
        varchar Status
    }
    SessionParticipants {
        int StudySessionId PK,FK
        text UserId PK,FK
        timestamptz JoinedAtUtc
    }
    AcademicTasks {
        int Id PK
        text UserId FK
        varchar Title
        varchar Course
        timestamptz DueDateUtc
        varchar Priority
        bool IsCompleted
    }
    CalendarEvents {
        int Id PK
        text UserId FK
        varchar Title
        varchar EventType
        varchar Course
        timestamptz StartTimeUtc
        timestamptz EndTimeUtc
    }
    Notifications {
        int Id PK
        text UserId FK
        varchar Type
        varchar Title
        varchar DedupKey
        bool IsRead
    }
    AppMetadata {
        varchar Key PK
        varchar Value
    }
```

* One user organizes many sessions (1:N).
* Users and sessions have a many-to-many relationship through `SessionParticipants`. The organizer is also stored as a participant, so the capacity count includes the organizer.
* Tasks, calendar events and notifications belong to exactly one user and are private.
* The calendar does **not** copy sessions or tasks; `CalendarController.Index` reads them through these relationships.

## Authentication and Authorization

* **Identity.** `AddIdentity<ApplicationUser, IdentityRole>` with EF Core stores. Passwords are hashed by Identity's PBKDF2 hasher (stored hashes start with `AQAAAAIAAYag…`).
* **Password policy.** Minimum 8 characters, at least one digit, one lowercase and one uppercase letter; no symbol required.
* **Lockout.** Enabled for new users; 10 failed attempts lock the account for 1 minute.
* **E-mail confirmation.** Disabled (`RequireConfirmedAccount = false`) because there is no mail service in the local environment.
* **Cookie.** Name `Nextudy.Auth`, HttpOnly, SameSite=Lax, 8-hour sliding expiration; `Secure` is forced only in Production. Login path `/Account/Login`, access-denied path `/Account/AccessDenied`.
* **Authorization.** Controller-level `[Authorize]`; per-record ownership checks inside actions (Section 12). There are no roles.
* **Antiforgery.** Global `AutoValidateAntiforgeryTokenAttribute`; cookie `Nextudy.Antiforgery`. A POST without a token returns 400.
* **Demo login.** `POST /Account/DemoLogin` signs in one of the four fixed demo e-mails with the configured demo password. It returns 404 unless the environment is `LocalDemo` **and** `Demo:Enabled` is true.
* **Security headers** (middleware in `Program.cs`): `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: same-origin`, and `Content-Security-Policy: default-src 'self'; …`.

## Application Routing

Nextudy uses one conventional route: `{controller=Home}/{action=Index}/{id?}` plus the attribute route `Home/StatusCode/{code:int}` for status-code pages (`UseStatusCodePagesWithReExecute`).

| URL | Page |
|---|---|
| `/` | Public home page |
| `/Home/About`, `/Home/HowItWorks`, `/Home/Rules`, `/Home/Privacy`, `/Home/Contact` | Public information pages |
| `/Account/Login`, `/Account/Register` | Sign-in and registration |
| `/Dashboard` | Personal dashboard |
| `/StudySessions` | Browse, search and filter (`?search=&subject=&date=&availability=open|full|all&when=upcoming|past|all`) |
| `/StudySessions/Mine` | Organized, joined and past sessions |
| `/StudySessions/Details/{id}`, `/Create`, `/Edit/{id}`, `/Delete/{id}` | Session pages |
| `/Tasks?filter=pending|overdue|completed` | Task list |
| `/Calendar?year=2026&month=12` | Monthly calendar |
| `/Calendar/Event/{id}`, `/Calendar/CreateEvent?date=&type=`, `/Calendar/EditEvent/{id}` | Event pages |
| `/Notifications?filter=unread` | Notifications |
| `/Profile` | Profile and password change |

## Configuration Management

Configuration is layered by ASP.NET Core: `appsettings.json` → `appsettings.{Environment}.json` → user secrets (Development only) → environment variables → command line.

| Setting | `appsettings.json` | `Development` | `LocalDemo` |
|---|---|---|---|
| `Database:MigrateOnStartup` | false | true | true |
| `Demo:Enabled` | false | (false) | true |
| `Demo:SeedOnStartup` | false | (false) | true |
| `Demo:Password` | — | — | `Demo123!` (fictional demo accounts only) |
| `Demo:ExpectedDatabaseName` | — | — | `nextudy_local` |
| `AllowedHosts` | `*` | `*` | `localhost;127.0.0.1;[::1]` |

`DemoMode` (registered as a singleton) is active only when the environment name is `LocalDemo` **and** `Demo:Enabled` is true. The `Testing` environment is used by the integration tests; `Production` enables HTTPS redirection and HSTS but is not used by this project.

## Database Migrations

Migrations live in `Nextudy/Data/Migrations/`. There is currently one migration, `InitialCreate` (20261202144503). They are applied by:

* `./setup-local.sh`;
* automatically on startup when `Database:MigrateOnStartup` is true (Development, LocalDemo);
* manually: `cd Nextudy && dotnet run --no-launch-profile -- db migrate` (with the environment variables set).

To change the model:

```bash
cd Nextudy
dotnet ef migrations add AddStudyGroupNotes -o Data/Migrations
dotnet ef migrations script --idempotent -o ../database/schema/nextudy_schema.sql   # refresh SQL file
```

### Relationship Between the SQL Files and EF Core Migrations

EF Core migrations are the **single source of truth** for the schema. The SQL files in `database/` are derived artifacts for reviewers and for environments without the .NET tooling:

| File | Content | How to use |
|---|---|---|
| `database/schema/nextudy_schema.sql` | Output of `dotnet ef migrations script --idempotent`. Every block checks `__EFMigrationsHistory` and the script records the migration it applied. | `psql -d nextudy_local -f database/schema/nextudy_schema.sql`. Running it twice is safe, and the application's own `db migrate` afterwards finds nothing to do. Verified on December 3, 2026 against an empty scratch database. |
| `database/demo-data/nextudy_demo_data.sql` | `pg_dump --data-only --column-inserts` of a freshly reset demo database (4 fictional users, 19 sessions, 38 participations, 18 tasks, 36 events, 2 notifications, 2 metadata rows). | Load into an **empty** schema after the schema script. Dates are fixed to the snapshot day, so `./reset-demo.sh` (which reseeds with dates relative to today) is the preferred method. |

Do not edit the generated SQL by hand; regenerate it after adding a migration.

## Demo Data Seeding

`Data/DemoDataSeeder.cs` creates fictional data only when `DemoMode.IsActive`. Every step checks what already exists, so seeding is idempotent and runs on every LocalDemo start.

| Data | Content |
|---|---|
| Accounts (`DemoOptions.Accounts`) | Alex Morgan (Computer Science), Sarah Wilson (Computer Engineering), Michael Chen (Information Systems), Emma Davis (Mathematics); e-mails `*@nextudy.demo`; password `Demo123!` |
| Study sessions | 11 scenario sessions (one starting within hours, partially filled, one full 3/3, two completed, one cancelled) plus 8 "joinable" open sessions by Michael and Emma — 19 in total |
| Tasks | 18 tasks across the four users (pending, completed, overdue) |
| Calendar events | 9 per user — exams, assignments, a class and personal events (36 total) |
| Notifications | Two "New participant" activity notifications; reminders are generated on first page load |
| Metadata | `environment = LocalDemo`, `demo-seeded-at-utc` |

All seeded dates are relative to the day of seeding. Commands: `dotnet run -- db seed` (idempotent) and `dotnet run -- db reset --confirm` (via `./reset-demo.sh`).

**Reset safety** (`Data/DatabaseMaintenance.cs`). A reset is refused unless all of these hold: environment is `LocalDemo`; demo mode enabled; every configured host is a loopback address; the configured and the connected database are both `nextudy_local`; and the database carries the `LocalDemo` marker (or has no users). It then runs `TRUNCATE … RESTART IDENTITY CASCADE` on the application's own tables and reseeds. It never drops databases, containers or volumes.

## Error Handling

| Situation | Behavior |
|---|---|
| Unhandled exception (non-Development) | `UseExceptionHandler("/Home/Error")` shows a friendly page without stack traces |
| Database unreachable / missing / wrong password | `HomeController.IsDatabaseUnavailable` detects `SocketException`, transient `NpgsqlException` or SQL states `3D000`, `28P01`, `57P03` and returns **503 "Database unavailable"** with start instructions |
| 400 / 403 / 404 | `UseStatusCodePagesWithReExecute` renders `Error.cshtml` with "Bad request", "Access denied" or "Page not found" |
| Startup migration/seed failure | Logged as critical; the app still starts and pages show the 503 page until PostgreSQL is available |
| Validation errors | Data-annotation and `IValidatableObject` messages next to fields; client-side checks via jQuery Validation; server-side always re-validates |
| Business rule violations | `TempData["Error"]` messages from `JoinMessage` / `LeaveMessage` |
| Developer exception page | Only in `Development` |

Logs are written to the console; when started by `start-local.sh` they go to `.nextudy/app.log`.

## Testing Procedures

### Automated Tests

```bash
./start-local.sh            # or at least: docker compose --env-file .env up -d db
dotnet test Nextudy.sln
```

* `Nextudy.Tests/UnitTests.cs` — pure logic: session display status, joining window, task status, form validation, password confirmation, local/UTC conversion.
* `Nextudy.Tests/IntegrationTests.cs` — runs the real app through `WebApplicationFactory<Program>` in the `Testing` environment against PostgreSQL.
* `Nextudy.Tests/TestDatabase.cs` — fixture `NextudyFactory`. It reads `.env` (or `NEXTUDY_TEST_CONNECTION`), **refuses any database whose name does not end in `_test`**, drops and recreates the test database, and applies migrations.

Result on December 3, 2026: **36 passed, 0 failed, 0 skipped** (≈5 s). The test log contains one expected "Failed executing DbCommand" line produced by the test that proves the database rejects duplicate participation.

### Manual and Browser Tests

`DEMO_GUIDE.md` is the scripted manual test. The browser end-to-end run used for the deliverables (Playwright with Google Chrome, 42 checks) is summarized in the Project Report, Section "Actual Test Results", and in `LOCAL_TEST_REPORT.md`.

### Regenerating the Documentation

```bash
cd Documentation/build
npm install          # first time only (needs internet)
npm run build        # writes Documentation/*.pdf from Documentation/source/*.md
```

The build requires Node.js 18+ and an installed Google Chrome.

## Troubleshooting

| Problem | Cause / fix |
|---|---|
| `Port 5000 is in use` | macOS AirPlay Receiver. The script uses the next free port (5050). To free 5000: System Settings → General → AirDrop & Handoff → AirPlay Receiver off. |
| `Docker is installed but not running` | Start Docker Desktop and retry. |
| `Port 5433 is already in use` | Set `NEXTUDY_DB_PORT=5434` in `.env`, rerun `./setup-local.sh`. |
| Page shows "Database unavailable" (503) | PostgreSQL is not running: `./start-local.sh`. |
| `password authentication failed` | `.env` password changed after the volume was created. Restore it, or (deletes data) `docker compose --env-file .env down -v` and rerun setup. |
| `ConnectionStrings:DefaultConnection is not configured` | Start through the scripts, or set the environment variable / user secret. |
| Demo sign-in fails or dates look old | `./reset-demo.sh --confirm` |
| Integration tests refuse to run | The test database name must end with `_test`; run `./setup-local.sh` so `.env` exists. |
| `dotnet ef` not found | `dotnet tool install -g dotnet-ef --version 10.0.15` |
| Build errors after pulling | `dotnet restore Nextudy.sln` (needs internet). |
| App exits at startup | Read `.nextudy/app.log`. |

## Maintenance Instructions

1. **Before a demonstration:** `./reset-demo.sh --confirm` then `./start-local.sh`.
2. **After pulling changes:** `dotnet restore`, `dotnet build`, `dotnet test`. Migrations are applied automatically on the next LocalDemo start.
3. **Dependency updates:** keep all `Microsoft.*` 10.0.x packages on the same patch version; update `Npgsql.EntityFrameworkCore.PostgreSQL` to a 10.x release; run the full test suite afterwards.
4. **Schema changes:** add a migration (Section 22), regenerate `database/schema/nextudy_schema.sql`, update this guide.
5. **Backups (optional):** `docker exec nextudy-postgres pg_dump -U nextudy_demo nextudy_local > backup.sql` (dump files are git-ignored).
6. **Never commit** `.env`, `bin/`, `obj/`, logs or database dumps; `.gitignore` already excludes them.
7. **Documentation:** edit the Markdown in `Documentation/source/` and rebuild the PDFs.

## Known Limitations

* Reminders are generated when a signed-in student loads a page; there is no background scheduler, and there is no e-mail, SMS or push delivery.
* All times use the server computer's local time zone; all users are assumed to be in that zone.
* No e-mail confirmation and no "forgot password" flow (no mail service). Users can change their password on the Profile page.
* No roles or administrator interface; there is no moderation of sessions created by students.
* Seeded demo dates are relative to the seeding day; reset before presenting.
* The PowerShell scripts and the non-Docker PostgreSQL path were not executed during verification.
* The application is configured and tested for a single local machine. It is not hardened for production hosting (no HTTPS certificate setup, no rate limiting, no distributed caching).
* Search uses PostgreSQL `ILIKE` over a maximum of 200 results; there is no pagination.

## Implementing Future Features

The following recipe keeps new work consistent with the existing architecture. The example adds a "study notes" feature attached to a session.

1. **Model.** Add `Models/SessionNote.cs` with `Id`, `StudySessionId`, `AuthorId`, `Text` (`[Required, StringLength(…)]`), `CreatedAtUtc`. Add navigation collections where useful.
2. **DbContext.** Add `public DbSet<SessionNote> SessionNotes => Set<SessionNote>();` and configure relationships, delete behavior and indexes in `OnModelCreating`.
3. **Migration.** `dotnet ef migrations add AddSessionNotes -o Data/Migrations`; inspect the generated file; regenerate `database/schema/nextudy_schema.sql`.
4. **Business rules.** Put rules that touch several tables or must be atomic into a service in `Services/` and register it with `builder.Services.AddScoped<…>()` in `Program.cs`.
5. **View model.** Create a form model in `ViewModels/` with validation attributes. Never bind entities directly.
6. **Controller.** Decorate with `[Authorize]`; filter every query by `User.GetUserId()` for private data or check organizer ownership and return `Forbid()`; use `TempData["Success"]` and Post/Redirect/Get.
7. **Views.** Add Razor views under `Views/<Controller>/`; reuse CSS classes from `site.css` (`card`, `btn btn-primary`, `badge`, `list-item`) and icons from `Infrastructure/Icons.cs`. Do not add CDN links — the CSP will block them; place libraries in `wwwroot/lib/`.
8. **Notifications.** For a new reminder, add a `NotificationType` value and a candidate in `NotificationService.SyncRemindersAsync` with a stable `DedupKey`.
9. **Demo data.** Extend `DemoDataSeeder` idempotently (check before inserting).
10. **Tests.** Add unit tests for pure rules and integration tests (`IntegrationTests.cs`) for HTTP flows, authorization and data integrity.
11. **Documentation.** Update README.md, this guide and the User Manual.

Candidate features suggested by the original idea notes (`Ideas.md`) and the current limitations: notifying a student when a study partner from a previous session hosts a new one, background reminder delivery, e-mail confirmation and password reset, administrator moderation, and per-user time zones.
