# Nextudy

Nextudy helps university students organize their academic schedule, find study partners, create and join study sessions, manage academic tasks, and track assignments and exams.

It is a Software Engineering group project at Cleveland State University. This repository runs **entirely on a local computer** for demonstrations and functional testing. It needs no cloud hosting, paid services, external APIs, or internet connection after the first setup.

> **Quick start (macOS / Linux)**
> ```bash
> ./setup-local.sh     # once: checks tools, creates .env, starts PostgreSQL, migrates, seeds demo data, builds
> ./start-local.sh     # starts the app and prints the URL + demo logins
> ```
> Windows: `.\setup-local.ps1` then `.\start-local.ps1` (see [Windows](#windows)).
>
> Open the printed URL, normally **http://localhost:5000**. On macOS port 5000 is usually taken by AirPlay Receiver, so the script falls back to **http://localhost:5050** and prints which one it used.
>
> Demo login: `alex@nextudy.demo` / `Demo123!` (or the **Sign In as Demo Student** button).

## Documentation

| Document | Audience | PDF | Editable source |
|---|---|---|---|
| Project Report | Instructor | [Documentation/Project_Report.pdf](Documentation/Project_Report.pdf) | [Project_Report.md](Documentation/source/Project_Report.md) |
| User Manual | Students using Nextudy | [Documentation/User_Manual.pdf](Documentation/User_Manual.pdf) | [User_Manual.md](Documentation/source/User_Manual.md) |
| Developer Guide | Maintainers | [Documentation/Developer_Guide.pdf](Documentation/Developer_Guide.pdf) | [Developer_Guide.md](Documentation/source/Developer_Guide.md) |
| Demo script | Presenter | — | [DEMO_GUIDE.md](DEMO_GUIDE.md) |
| Test report | Instructor / maintainers | — | [LOCAL_TEST_REPORT.md](LOCAL_TEST_REPORT.md) |
| Running on another computer | Presenter | — | [RUN_ON_ANOTHER_DEVICE.md](RUN_ON_ANOTHER_DEVICE.md) |
| Database files | Maintainers | — | [database/README.md](database/README.md) |

Screenshots used in the documents are in [Documentation/images](Documentation/images). The PDFs are generated from the Markdown sources with `cd Documentation/build && npm install && npm run build` (Node.js 18+ and Google Chrome required).

## Course

CIS 434 / CIS 534 / EEC 521 Software Engineering, Fall 2026, Cleveland State University. Instructor: Yongjian Fu. Group project (Waterfall methodology; textbook: I. Sommerville, *Software Engineering*, 10th ed.).

## Team

| Member | Verified contribution |
|---|---|
| Ata Ustundag | Git author: initial ASP.NET Core MVC project, idea notes (`Ideas.md`), UI prototypes (`Nextudy/Prototype Views`) |
| Umut Mert Kutlu | Git author: two "Update Nextudy files" commits |
| *[Other team members and roles — to be completed by the team]* | |

Only contributions visible in the Git history are listed. The current implementation had not yet been committed when this README was written.

---

## Contents
1. [Features](#features)
2. [Technology stack](#technology-stack)
3. [Architecture](#architecture)
4. [System requirements](#system-requirements)
5. [Installation (macOS / Linux)](#installation-macos--linux)
6. [Windows](#windows)
7. [Database configuration](#database-configuration)
8. [Migrations](#migrations)
9. [Starting, stopping and manual commands](#starting-stopping-and-manual-commands)
10. [Demo accounts](#demo-accounts)
11. [Resetting the demo data](#resetting-the-demo-data)
12. [Testing](#testing)
13. [Offline operation](#offline-operation)
14. [Troubleshooting](#troubleshooting)
15. [Known limitations](#known-limitations)

---

## Features

| Area | What works |
|---|---|
| Accounts | Register, log in, log out, profile edit, change password (ASP.NET Core Identity, hashed passwords, lockout after 10 failed attempts) |
| Dashboard | Welcome banner, stats, upcoming/joined sessions, exams, assignments, pending and completed tasks, reminders, activity summary, quick actions. Everything is calculated from the database. |
| Study sessions | Create, browse, search (title/subject/course/description), filter (subject, date, availability, upcoming/past), details, join, **withdraw** (from the session card, Dashboard, My Sessions or the details page; the seat is freed immediately), edit, cancel, delete, "My Sessions" |
| Business rules | No double joins (DB composite key and check), no joining full, cancelled, started or finished sessions, capacity enforced server-side under a row lock (`SELECT … FOR UPDATE`), only the organizer can edit, cancel or delete, end time must be after start, capacity can't drop below current participants |
| Tasks | Create, edit, delete, complete, reopen, deadlines, priorities. Status is **Pending / Completed / Overdue**, with overdue calculated from the deadline |
| Calendar | Monthly grid with previous/next/today, today indicator, colour-coded event types, agenda list. Shows the user's own events, task deadlines, and sessions they organize or joined (read through relationships, not copied) |
| Calendar events | Create, edit and delete exams, assignments, classes, personal and other events |
| Notifications | In-app only: reminders for sessions (24 h), exams and assignments (3 days), other events (24 h), tasks due within 24 h, overdue tasks. Also "someone joined your session" and "session cancelled". Unread badge, mark read, mark all read. De-duplicated by a unique key. |
| Demo mode | Seeded fictional data, a "Demo Accounts" panel and one-click demo sign-in on the login page, **only** in the `LocalDemo` environment |

## Technology stack

* **ASP.NET Core MVC** on **.NET 10** (C#), Razor views
* **PostgreSQL 17** via **Entity Framework Core 10** + **Npgsql** (`Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.4)
* **ASP.NET Core Identity** (cookie authentication)
* HTML, CSS, vanilla JavaScript, with jQuery Validation for client-side form checks (stored locally)
* Docker Compose for the local database (optional)
* xUnit + `Microsoft.AspNetCore.Mvc.Testing` for automated tests
* Process: Waterfall (course requirement)

## Architecture

```
Nextudy.sln
├── Nextudy/                         ASP.NET Core MVC web app
│   ├── Program.cs                   DI, Identity, security headers, routing, `db …` maintenance commands
│   ├── Controllers/                 Home, Account, Dashboard, StudySessions, Tasks, Calendar, Notifications, Profile
│   ├── Models/                      EF entities: ApplicationUser, StudySession, SessionParticipant,
│   │                                AcademicTask, CalendarEvent, Notification, AppMetadata
│   ├── ViewModels/                  Form and page models with validation
│   ├── Services/                    StudySessionService (join/leave/cancel rules), NotificationService (reminders)
│   ├── Data/                        ApplicationDbContext, Migrations, DemoDataSeeder, DatabaseMaintenance (guarded reset)
│   ├── Infrastructure/              Time-zone helpers, icons, view base class, validation attribute
│   ├── Views/                       Razor views (layout, auth layout, pages, partials)
│   ├── wwwroot/                     site.css, site.js, mascot image, lib/ (fonts, jQuery, validation), all local
│   ├── appsettings.json             Safe defaults (demo disabled)
│   ├── appsettings.Development.json Developer settings (auto-migrate)
│   └── appsettings.LocalDemo.json   Demo settings (demo enabled, seeding, demo password). No DB credentials.
├── Nextudy.Tests/                   Unit + integration tests (isolated `nextudy_test` database)
├── Documentation/                   Project_Report.pdf, User_Manual.pdf, Developer_Guide.pdf,
│                                    source/ (Markdown), images/ (screenshots), build/ (PDF + E2E tooling)
├── compose.yaml                     PostgreSQL 17 container (loopback-only port, health check, named volume)
├── database/init/                   One-time container init (creates the test database)
├── database/schema/                 nextudy_schema.sql: idempotent SQL generated from the EF Core migrations
├── database/demo-data/              nextudy_demo_data.sql: snapshot of the fictional demo data
├── scripts/common.sh|ps1            Shared script helpers
├── setup-local / start-local / stop-local / reset-demo (.sh and .ps1)
├── .env.example                     Documented local settings (copy → .env, git-ignored)
├── DEMO_GUIDE.md                    5–7 minute presentation script
└── LOCAL_TEST_REPORT.md             Test results
```

**Request flow:** browser → MVC controller (`[Authorize]`, global antiforgery validation) → services / EF Core (parameterized SQL) → PostgreSQL → Razor view.

**Data model**

* `ApplicationUser` 1—* `StudySession` (organizer)
* `ApplicationUser` *—* `StudySession` through `SessionParticipant` (composite PK `StudySessionId + UserId` blocks duplicates). The organizer is also stored as the first participant, so capacity includes the organizer.
* `ApplicationUser` 1—* `AcademicTask`, `CalendarEvent`, `Notification`. These are private and every query filters by the signed-in user's id.
* Exams and assignments are `CalendarEvent` rows with `EventType = Exam | Assignment`, so there are no redundant tables.
* `Notification (UserId, DedupKey)` is unique, so a reminder can never be stored twice.
* Check constraints: session end > start, capacity 2–50.
* All timestamps are stored in UTC (`timestamptz`) and shown in the computer's local time zone.

**Environments**

| Environment | Used for | Demo features | DB migrate on start |
|---|---|---|---|
| `LocalDemo` | presentations (the scripts use this) | **on** | yes |
| `Development` | coding in Rider / VS | off | yes |
| `Testing` | automated tests | off | test fixture handles it |
| `Production` | not used by this project | off | no; HTTPS + HSTS enforced |

## System requirements

| Requirement | Version | Notes |
|---|---|---|
| .NET SDK | **10.0.x** (tested with 10.0.302) | https://dotnet.microsoft.com/download/dotnet/10.0 |
| PostgreSQL | **17** (image `postgres:17.12-alpine`) | via Docker (recommended) *or* a local install (14+ should work) |
| Docker Desktop | any recent version with Compose v2 | optional if you use a local PostgreSQL |
| Browser | current Chrome, Edge, Firefox or Safari | |
| OS | macOS, Linux, Windows 10/11 | |

Internet access is needed **only for the first setup**: to download NuGet packages (`dotnet restore`) and the PostgreSQL Docker image. Everything else (fonts, scripts, images) is already in the repository.

## Installation (macOS / Linux)

```bash
cd Nextudy                 # repository root (contains Nextudy.sln)
./setup-local.sh
```

`setup-local.sh`:
1. Checks that the .NET 10 SDK and Docker are installed and that Docker is running.
2. Creates `.env` from `.env.example` with a random local-only database password (an existing `.env` is kept).
3. Runs `dotnet restore`.
4. Starts the `nextudy-postgres` container and waits for its health check.
5. Builds the app.
6. Applies EF Core migrations.
7. Seeds demo data (idempotent).
8. Stops with a clear `ERROR:` message if any step fails.

Then run `./start-local.sh`.

## Windows

Use **PowerShell** in the repository root:

```powershell
Set-ExecutionPolicy -Scope Process Bypass   # allow the local scripts for this window only
.\setup-local.ps1
.\start-local.ps1        # or .\start-local.ps1 -Foreground
.\stop-local.ps1         # add -KeepDb to leave PostgreSQL running
.\reset-demo.ps1         # asks you to type RESET
```

Requirements are the same: .NET 10 SDK and Docker Desktop (WSL 2 backend), or a local PostgreSQL with `NEXTUDY_USE_DOCKER=false`.
*The PowerShell scripts mirror the bash scripts but were not run during local testing; see LOCAL_TEST_REPORT.md.*

## Database configuration

All settings live in `.env` (git-ignored; template: `.env.example`):

| Variable | Default | Meaning |
|---|---|---|
| `NEXTUDY_USE_DOCKER` | `true` | `false` = use an existing local PostgreSQL |
| `NEXTUDY_DB_HOST` | `localhost` | must be a loopback address for reset to work |
| `NEXTUDY_DB_PORT` | `5433` | host port (5433 avoids a locally installed PostgreSQL on 5432) |
| `NEXTUDY_DB_NAME` | `nextudy_local` | the dedicated demo database |
| `NEXTUDY_DB_USER` | `nextudy_demo` | |
| `NEXTUDY_DB_PASSWORD` | random | generated by setup; local only |
| `NEXTUDY_TEST_DB_NAME` | `nextudy_test` | separate database for destructive tests |
| `NEXTUDY_APP_PORT` | `5000` | preferred web port (falls back automatically if busy) |

The scripts build `ConnectionStrings__DefaultConnection` from these values and set `ASPNETCORE_ENVIRONMENT=LocalDemo`. No connection string or password is stored in any tracked `appsettings*.json`.

**Docker details** (`compose.yaml`): `postgres:17.12-alpine`, container `nextudy-postgres`, named volume `nextudy_pgdata` (data survives restarts), port bound to `127.0.0.1` only, `pg_isready` health check, and `database/init/01-create-test-database.sh` creates `nextudy_test` the first time the volume is created.

### Without Docker (existing local PostgreSQL)

1. Create the role and databases (adjust the password):
   ```sql
   CREATE ROLE nextudy_demo LOGIN PASSWORD 'choose-a-local-password';
   CREATE DATABASE nextudy_local OWNER nextudy_demo;
   CREATE DATABASE nextudy_test  OWNER nextudy_demo;   -- only needed for the integration tests
   ```
   e.g. `psql -U postgres -h localhost -f create.sql` (macOS Homebrew: `psql postgres`).
2. Create `.env` from `.env.example` and set `NEXTUDY_USE_DOCKER=false`, `NEXTUDY_DB_PORT=5432` (or your port) and `NEXTUDY_DB_PASSWORD`.
3. Run `./setup-local.sh` (or `.ps1`) as usual. It skips Docker and checks that the server is reachable.

## Migrations

Migrations are in `Nextudy/Data/Migrations` (`InitialCreate`). They are applied:
* by `./setup-local.sh`,
* automatically when the app starts in `LocalDemo` or `Development`,
* manually: `cd Nextudy && dotnet run --no-launch-profile -- db migrate` (with the environment variables below).

Creating a new migration after changing the model (needs `dotnet tool install -g dotnet-ef`):
```bash
cd Nextudy
dotnet ef migrations add <Name> -o Data/Migrations
dotnet ef migrations script --idempotent -o ../database/schema/nextudy_schema.sql   # keep the SQL file in sync
```

### SQL files (optional, do not conflict with migrations)

EF Core migrations are the source of truth. The SQL files are generated from them for reviewers or for setting up a database without the .NET tools:

```bash
# into an empty database, e.g. nextudy_local
psql -h localhost -p 5433 -U nextudy_demo -d nextudy_local -f database/schema/nextudy_schema.sql
psql -h localhost -p 5433 -U nextudy_demo -d nextudy_local -f database/demo-data/nextudy_demo_data.sql   # optional
```

The schema script is idempotent and records the migration in `__EFMigrationsHistory`, so the app's own `db migrate` afterwards has nothing to do. The demo-data snapshot has fixed dates (December 3, 2026); `./reset-demo.sh` is the preferred way to get demo data with dates relative to today. See [database/README.md](database/README.md).

## Starting, stopping and manual commands

| Script | What it does |
|---|---|
| `./start-local.sh` | starts PostgreSQL if needed, builds, starts the app in the background on `http://localhost:<port>` (log: `.nextudy/app.log`), prints URL + demo logins |
| `./start-local.sh --foreground` | same, but runs in the terminal (Ctrl+C stops) |
| `./stop-local.sh` | stops the app process recorded in `.nextudy/app.pid` and the `nextudy-postgres` container. The data volume is kept, and nothing else is touched |
| `./stop-local.sh --keep-db` | stops only the app |
| `./reset-demo.sh` | see [Resetting](#resetting-the-demo-data) |

**Manual fallback (macOS/Linux)**

```bash
docker compose --env-file .env up -d db          # start PostgreSQL
set -a; . ./.env; set +a
export ASPNETCORE_ENVIRONMENT=LocalDemo
export ConnectionStrings__DefaultConnection="Host=localhost;Port=$NEXTUDY_DB_PORT;Database=$NEXTUDY_DB_NAME;Username=$NEXTUDY_DB_USER;Password=$NEXTUDY_DB_PASSWORD"
cd Nextudy
dotnet run --no-launch-profile -- db migrate      # optional, also done on startup
dotnet run --no-launch-profile --urls http://localhost:5050
```

**Manual fallback (Windows PowerShell)**

```powershell
docker compose --env-file .env up -d db
$env:ASPNETCORE_ENVIRONMENT = "LocalDemo"
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5433;Database=nextudy_local;Username=nextudy_demo;Password=<from .env>"
cd Nextudy
dotnet run --no-launch-profile --urls http://localhost:5050
```

**From Rider / Visual Studio:** choose the `LocalDemo` launch profile and store the connection string once with user secrets:
```bash
cd Nextudy
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5433;Database=nextudy_local;Username=nextudy_demo;Password=<from .env>"
```

Maintenance commands (run in `Nextudy/` with the environment variables set): `dotnet run --no-launch-profile -- db migrate | db seed | db verify | db reset --confirm`.

## Demo accounts

Available only in the `LocalDemo` environment. All are fictional, with password **`Demo123!`**:

| Name | Email |
|---|---|
| Alex Morgan | alex@nextudy.demo |
| Sarah Wilson | sarah@nextudy.demo |
| Michael Chen | michael@nextudy.demo |
| Emma Davis | emma@nextudy.demo |

The login page shows a **Demo Accounts** panel with a **Sign In as Demo Student** button and one-click buttons for each student. These buttons post to `/Account/DemoLogin`, which runs the normal password sign-in for one of the four fixed demo emails. It returns 404 in every other environment or when `Demo:Enabled` is false, so it is not a general authentication bypass.

Seeded data: 19 study sessions (11 scenario sessions plus 8 open "joinable" sessions organized by Michael and Emma) across Software Engineering, Database Systems, Data Structures, Computer Networks, Operating Systems, Calculus, Computer Architecture and Programming Languages. They include open, partially filled, full, completed and cancelled sessions and one starting in a few hours (38 participations in total). There are 18 tasks (pending, completed, overdue), 9 calendar events per student (36 in total: exams, assignments, class, personal), and two activity notifications; reminders are generated on first use. All dates are relative to the day the data was seeded.

## Resetting the demo data

```bash
./reset-demo.sh            # asks you to type RESET
./reset-demo.sh --confirm  # non-interactive
```

Run it shortly before a presentation so all dates are fresh. Safety checks, all of which must pass:
1. explicit confirmation;
2. `.env` host is `localhost`/`127.0.0.1`/`::1` and the database is exactly `nextudy_local`;
3. inside the app (`db reset`), before touching the database: environment is `LocalDemo`, demo mode is enabled, host is loopback, and the configured database name matches `Demo:ExpectedDatabaseName`;
4. the connected `current_database()` matches, and the database carries the `LocalDemo` marker row written by the seeder (or has no users at all).

It then empties only Nextudy's own tables (`TRUNCATE … RESTART IDENTITY`) and reseeds. It never drops databases, containers or Docker volumes. Users who were signed in have to sign in again.

To remove everything Nextudy created in Docker (this deletes the data): `docker compose --env-file .env down -v`. That command is not used by any script.

## Testing

**Automated tests** (needs the database container running; uses the separate `nextudy_test` database, which is dropped and recreated on each run):

```bash
dotnet test Nextudy.sln
```

* `UnitTests`: session status, joining window, task status, form validation, time-zone conversion.
* `IntegrationTests`: joins, duplicates, full, cancelled, started and finished sessions, **concurrent joins** (12 parallel requests for 2 spots), duplicate-join race, DB unique constraint, leave rules, notification de-duplication, seeder idempotency and password hashing, reset refusal outside LocalDemo, login/logout/registration, antiforgery, cross-user authorization (sessions, tasks, events), task lifecycle, session validation, demo features disabled outside LocalDemo, no external resources in pages.

The fixture refuses any database whose name doesn't end in `_test`. To use another server: `NEXTUDY_TEST_CONNECTION="Host=…;Database=something_test;…" dotnet test`.

**Browser end-to-end test** (Playwright + installed Google Chrome; changes demo data, so reset afterwards):

```bash
./reset-demo.sh --confirm && ./start-local.sh
cd Documentation/build && npm install
CLEAN=1 node e2e-screenshots.mjs http://localhost:5050 ./screenshots ./e2e-results.json
cd ../.. && ./reset-demo.sh --confirm
```

**Latest results (December 3, 2026):** build 0 warnings / 0 errors · `dotnet test` **36/36 passed** · browser E2E **42/42 passed** · data persisted across an app + database restart · SQL schema/data scripts verified on an empty database. Raw results: [Documentation/test-results-dotnet-2026-12-03.txt](Documentation/test-results-dotnet-2026-12-03.txt), [Documentation/test-results-e2e-2026-12-03.json](Documentation/test-results-e2e-2026-12-03.json). Not tested: PowerShell scripts, the non-Docker PostgreSQL path, a physically disconnected network, the change-password form in the browser, account lockout.

**Manual functional testing:** follow [DEMO_GUIDE.md](DEMO_GUIDE.md). Detailed results are in [LOCAL_TEST_REPORT.md](LOCAL_TEST_REPORT.md) and in the Project Report.

## Offline operation

After `./setup-local.sh` has completed once, the app works without internet:

* Fonts (DM Sans, Manrope; SIL OFL), jQuery and jQuery Validation (MIT), the mascot image and the favicon are served from `Nextudy/wwwroot`. License files are next to each library in `wwwroot/lib/`.
* The app sends a `Content-Security-Policy` that only allows resources from its own origin, so an accidental CDN link would be blocked and show up as a console error.
* There is no analytics, e-mail, SMS, push, OAuth or external calendar integration. Notifications are **in-app only**, and the notifications page says so.
* Docker needs the `postgres:17.12-alpine` image to be downloaded once. After that, `start-local.sh` works offline.

## Troubleshooting

| Problem | Fix |
|---|---|
| `Port 5000 is in use` | Normal on macOS (AirPlay Receiver). The script uses the next free port (usually 5050) and prints it. To get 5000: System Settings → General → AirDrop & Handoff → turn off *AirPlay Receiver*. |
| `Docker is installed but not running` | Start Docker Desktop, wait until it says *running*, retry. |
| `Port 5433 is already in use` | Set `NEXTUDY_DB_PORT=5434` (any free port) in `.env`, then `./setup-local.sh`. |
| Page says **"Database unavailable"** | PostgreSQL is not running: `./start-local.sh` (or `docker compose --env-file .env up -d db`). |
| `password authentication failed` | `.env` was changed after the volume was created. Restore the old password, or (this deletes the data) `docker compose --env-file .env down -v` and rerun setup. |
| Demo sign-in fails | Run `./reset-demo.sh` to recreate the demo accounts. |
| Dates in demo data look old | Run `./reset-demo.sh` before presenting. |
| `ConnectionStrings:DefaultConnection is not configured` | Start through the scripts, or set the environment variable / user secret (see Manual fallback). |
| Build errors after pulling | `dotnet restore Nextudy.sln` (needs internet), then retry. |
| App doesn't start | Look at `.nextudy/app.log`. |

## Known limitations

* Reminders are generated when a student opens pages (dashboard, notifications, any page with the nav badge), not by a background scheduler. They are in-app only, with no e-mail, SMS or push.
* Times use the computer's local time zone, and all users are assumed to be in that zone (fine for a single-machine demo).
* No password reset by e-mail and no e-mail confirmation (no mail service in a local demo). Users can change their password on the Profile page.
* Seeded dates are relative to the seeding day. Reset before presenting.
* The Windows PowerShell scripts were written to match the bash scripts but were not executed during testing (no PowerShell on the test machine).
* The demo is designed for one computer. It is not hardened for multi-user production hosting.
* No administrator role or moderation; no pagination of search results (first 200 matches).
