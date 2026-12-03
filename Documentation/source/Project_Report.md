---
title: Nextudy
subtitle: Final Project Report
header: Nextudy — Final Project Report
institution:
  - Cleveland State University
  - Software Engineering Course Project
  - <span class="placeholder">[Course number and section — to be completed by the team]</span>
cover:
  - "Instructor: <span class='placeholder'>[Instructor name — to be completed]</span>"
  - "Team members: <span class='placeholder'>[Full team list — to be completed]</span>"
  - "Contributors verified in the Git history: Ata Ustundag, Umut Mert Kutlu"
  - Submitted December 3, 2026
note: Editable source&#58; Documentation/source/Project_Report.md
---

## Executive Summary

Nextudy is a web application that helps university students organize their academic life around collaborative study. A student can publish a study session for a course, other students can find it through search and filters and join it until it is full, and every student keeps a private list of academic tasks, a monthly calendar of exams, assignments, classes and personal events, and in-app reminders for what is coming next.

The system was built as a Software Engineering course project at Cleveland State University following the Waterfall methodology. It is implemented with ASP.NET Core MVC on .NET 10 (C#), Entity Framework Core 10 with the Npgsql provider, PostgreSQL 17 and ASP.NET Core Identity. The user interface is server-rendered with Razor views, plain CSS and a small amount of vanilla JavaScript.

The delivered system is a complete, locally runnable application. One script sets up the database in Docker, applies the schema migration and loads fictional demo data; another script starts the application. On December 3, 2026 the final build completed with no warnings or errors, all **36 automated tests** passed, and a **42-step browser end-to-end test** of the real user workflows passed in Google Chrome. Data persisted across a full restart of the application and the database.

The main limitations are deliberate consequences of the local-demonstration scope: reminders are shown only inside the application, there is no e-mail-based account confirmation or password recovery, and the system is not configured for public internet hosting.

## Project Background

Students in technical programs frequently prepare for exams and projects in informal groups. Finding classmates who study the same course at a convenient time, keeping track of who is attending, and remembering deadlines across several courses are usually handled with a mix of messaging apps, paper planners and generic calendars. None of these tools connects a study group to the student's own deadlines.

The Nextudy team began the project in September 2026. The earliest artifacts in the repository are an idea document (`Ideas.md`) that lists the planned public pages (Home, About, Privacy, Login, Register, How It Works, Rules, Contact Us) and the pages after login (personal dashboard, settings, available study rooms, hosting a room), and a set of user-interface prototypes in `Nextudy/Prototype Views/` — images of the home, login and sign-up pages and a static HTML prototype of the public website. The visual identity defined there (the blue color `#4267e7`, the "nextudy" wordmark and a fox mascot) was carried into the final application.

## Problem Statement

University students lack a single, simple tool that lets them (1) discover and join study sessions organized by classmates for specific courses, with a fair limit on group size, and (2) keep their own academic obligations — tasks, exams, assignment deadlines and classes — in one place together with the sessions they attend, with timely reminders. Existing general-purpose tools require manual coordination, do not enforce capacity, and do not combine group study with personal deadlines.

## Project Objectives

1. Allow students to create an account and sign in securely.
2. Allow students to create study sessions with a subject, course code, location, time window and maximum number of participants.
3. Allow students to find sessions through keyword search and filters and to join or withdraw from them, while the system enforces capacity and prevents duplicate participation.
4. Give organizers exclusive control to edit, cancel or delete their sessions, and inform participants when a session is cancelled.
5. Provide private academic task management with deadlines, priorities and automatic overdue detection.
6. Provide a monthly calendar that combines personal events, task deadlines and the student's study sessions.
7. Generate in-app reminders for upcoming sessions, exams, assignments, events and tasks without duplicates.
8. Provide a personal dashboard summarizing all of the above.
9. Make the system easy to install and demonstrate reliably on a single computer, with repeatable demo data.

## Project Scope

**In scope (implemented):** account registration, login, logout, profile editing and password change; dashboard; study session creation, browsing, search, filtering, details, joining, withdrawing, editing, cancelling and deleting; "My Sessions"; academic tasks with completion and overdue status; monthly calendar with exam, assignment, class, personal and other events; in-app notifications and reminders; public information pages; friendly error pages; local setup, start, stop and demo-reset scripts; automated tests.

**Out of scope:** public internet deployment and HTTPS certificate management; e-mail, SMS or push notifications; e-mail confirmation and "forgot password"; chat or video features; integration with university systems or external calendars; administrator and moderation features; native mobile applications (the web interface is responsive instead).

## Functional Requirements

The requirements below describe the behavior that is implemented in the delivered system. Each is traced to verification in Section 18.

| ID | Requirement |
|---|---|
| FR-01 | The system shall allow a visitor to register with full name, e-mail, optional major and a password (minimum 8 characters with upper-case, lower-case and digit) confirmed twice. E-mail addresses must be unique. |
| FR-02 | The system shall allow a registered user to sign in with e-mail and password and to sign out. Wrong credentials show "Invalid email or password." |
| FR-03 | The system shall restrict all personal pages to signed-in users and redirect anonymous visitors to the login page. |
| FR-04 | The system shall show a dashboard with upcoming sessions, pending and overdue tasks, upcoming exams and assignments, reminders and activity statistics calculated from the database. |
| FR-05 | The system shall allow a user to create a study session with title, subject, optional course code, location, start and end time, maximum participants (2–50, including the organizer) and optional description. The organizer becomes the first participant. |
| FR-06 | The system shall list upcoming sessions and allow keyword search over title, subject, course code and description, and filtering by subject, date, availability (open/full) and time (upcoming/past/all). |
| FR-07 | The system shall allow a user to join an open session and shall reject joining a session that is full, cancelled, already started, already finished, or already joined. |
| FR-08 | The system shall allow a participant (not the organizer) to withdraw from a session that has not ended, immediately freeing the seat. |
| FR-09 | The system shall allow only the organizer to edit, cancel or delete a session; capacity cannot be reduced below the current number of participants. Participants are notified when a session is cancelled. |
| FR-10 | The system shall show each user the sessions they organize, the sessions they joined and their past sessions ("My Sessions"). |
| FR-11 | The system shall allow a user to create, edit, complete, reopen and delete private academic tasks with title, course, deadline, priority and description. Task status is Pending, Completed or Overdue (derived from the deadline). |
| FR-12 | The system shall display a monthly calendar with navigation that combines the user's events, task deadlines and sessions they organize or joined, color-coded by type, with an agenda list. |
| FR-13 | The system shall allow a user to create, view, edit and delete calendar events of type Exam, Assignment, Class, Personal or Other. |
| FR-14 | The system shall generate in-app reminders: sessions within 24 hours, exams and assignments within 3 days, other events within 24 hours, tasks due within 24 hours, and overdue tasks; and notifications when someone joins the user's session or a joined session is cancelled. Each reminder is created at most once. |
| FR-15 | The system shall show an unread notification count in the navigation bar and allow marking one or all notifications as read. |
| FR-16 | The system shall allow a user to update their full name and major and to change their password. |
| FR-17 | In the LocalDemo environment only, the system shall provide fictional demo accounts with one-click sign-in and a guarded command to reset the demo data. |

## Nonfunctional Requirements

| ID | Category | Requirement | How it is met |
|---|---|---|---|
| NFR-01 | Security | Passwords are never stored in plain text. | ASP.NET Core Identity PBKDF2 hashing |
| NFR-02 | Security | Users cannot read or change other users' private data or another organizer's session. | Ownership filters (404) and organizer checks (403) |
| NFR-03 | Security | All state-changing requests are protected against cross-site request forgery. | Global antiforgery validation filter |
| NFR-04 | Security | Repeated wrong passwords lock the account temporarily. | Lockout after 10 failures for 1 minute |
| NFR-05 | Data integrity | Capacity can never be exceeded and a student can never be stored twice in a session, even under concurrent requests. | Row lock (`SELECT … FOR UPDATE`), composite primary key, check constraints |
| NFR-06 | Reliability | Demo data can be reset safely without risk to other databases. | Multi-step verification before `TRUNCATE` |
| NFR-07 | Portability | The system runs on macOS, Linux and Windows with free software only. | .NET 10, Docker/PostgreSQL; shell and PowerShell scripts |
| NFR-08 | Offline operation | After the first setup no internet connection is needed. | All assets local; Content-Security-Policy `'self'` |
| NFR-09 | Usability | Pages are usable on desktop and on a 390-pixel-wide mobile screen without horizontal scrolling. | Responsive CSS, verified in the browser test |
| NFR-10 | Maintainability | The schema is version-controlled and reproducible; behavior is covered by automated tests. | EF Core migrations; xUnit test suite |
| NFR-11 | Usability | Errors are explained in plain language without technical details. | Friendly 400/403/404/500/503 pages, field validation messages |

## Waterfall Development Methodology

The course required the Waterfall model, in which the project moves through sequential phases and each phase produces artifacts that are the input of the next phase [1][2]. The table maps each phase to the artifacts that exist in the repository.

| Phase | Activities | Artifacts in the repository |
|---|---|---|
| 1. Requirements | Identify pages and user goals | `Ideas.md` (page list, logged-in features, future idea); Sections 6–7 of this report |
| 2. Design | Visual prototypes, page structure, data model, architecture | `Nextudy/Prototype Views/` (home, login and sign-up mock-ups; static HTML prototype dated September 27, 2026), `index.html` landing-page draft; EF Core model and migration |
| 3. Implementation | ASP.NET Core MVC application, database, scripts | `Nextudy/` source code, `Data/Migrations/20261202144503_InitialCreate`, setup scripts |
| 4. Testing / verification | Unit, integration, browser end-to-end and manual tests | `Nextudy.Tests/`, `LOCAL_TEST_REPORT.md`, `DEMO_GUIDE.md`, Section 18 |
| 5. Deployment | Local installation for the class demonstration | `setup-local`, `start-local`, `stop-local`, `reset-demo`, `compose.yaml` |
| 6. Maintenance | Guides for users and maintainers | README.md, User Manual, Developer Guide |

```mermaid
%% caption: Waterfall phases followed by the Nextudy project
flowchart LR
    R["Requirements<br/>Ideas.md"] --> D["Design<br/>Prototype Views"] --> I["Implementation<br/>ASP.NET Core MVC"] --> T["Testing<br/>36 automated + 42 E2E"] --> P["Deployment<br/>local scripts"] --> M["Maintenance<br/>documentation"]
```

As is common in practice, defects found during testing (for example, a mobile layout overflow found on December 3, 2026) were corrected in the implementation and then re-verified before the testing phase was closed.

## Requirements Analysis

**Stakeholders and actors.** The only human actor is the *student*. A student acts as an *organizer* for sessions they create and as a *participant* in sessions they join. The *presenter* who runs the local demonstration is a secondary stakeholder whose needs produced FR-17, NFR-06 and NFR-08.

```mermaid
%% caption: Use cases of the student actor
flowchart LR
    S(("Student")) --- A1["Register / Log in / Log out"]
    S --- A2["View dashboard"]
    S --- A3["Search and filter sessions"]
    S --- A4["Create session"]
    S --- A5["Join / withdraw"]
    S --- A6["Manage tasks"]
    S --- A7["Use calendar and events"]
    S --- A8["Read notifications"]
    S --- A9["Edit profile / change password"]
    O(("Organizer")) --- B1["Edit / cancel / delete own session"]
    O -. "is a" .-> S
```

**Key business rules derived during analysis.**

* The organizer occupies one seat, so capacity includes the organizer.
* Joining closes when the session starts; withdrawing is possible until it ends.
* A session's displayed status (Open, Full, In progress, Completed, Cancelled) is derived from time, capacity and cancellation, not stored, so it can never become inconsistent.
* A task is Overdue when it is not completed and its deadline has passed; only completion is stored.
* Exams and assignment deadlines are calendar events with a type, which avoids redundant tables.
* Reminders must never be duplicated, no matter how often pages are refreshed.

## System Architecture

Nextudy is a three-tier, server-rendered web application running on a single machine: the browser (presentation), the ASP.NET Core MVC application (application logic) and PostgreSQL (data).

```mermaid
%% caption: Deployment view of the local demonstration
flowchart LR
    subgraph PC["Presenter's computer"]
      B["Web browser"] -->|"http://localhost:5000 or 5050"| A["Nextudy (Kestrel, .NET 10)<br/>ASPNETCORE_ENVIRONMENT=LocalDemo"]
      A -->|"Npgsql, 127.0.0.1:5433"| C[("Docker container nextudy-postgres<br/>PostgreSQL 17, volume nextudy_pgdata")]
    end
```

The web application is a single project with these parts: controllers (request handling), view models (validated input), services (business rules that span several tables), the EF Core database context (data access), Razor views (HTML), and an infrastructure folder (time-zone conversion, validation attribute, icons, notification bell component). Configuration is environment-specific: `LocalDemo` enables the demo features, `Development` is used while coding, and `Testing` is used by the automated tests.

## MVC Architecture Diagram

```mermaid
%% caption: Model-View-Controller structure of Nextudy
flowchart TB
    subgraph V["View (Razor)"]
      V1["_Layout / _AuthLayout"]
      V2["Dashboard, StudySessions, Tasks,<br/>Calendar, Notifications, Profile, Account, Home views"]
      V3["NotificationBell view component"]
    end
    subgraph C["Controller"]
      C1["HomeController · AccountController · DashboardController"]
      C2["StudySessionsController · TasksController"]
      C3["CalendarController · NotificationsController · ProfileController"]
    end
    subgraph M["Model"]
      M1["Entities: ApplicationUser, StudySession, SessionParticipant,<br/>AcademicTask, CalendarEvent, Notification, AppMetadata"]
      M2["ViewModels (validated forms)"]
      M3["Services: StudySessionService, NotificationService"]
      M4["ApplicationDbContext (EF Core)"]
    end
    U["Browser"] -->|request| C
    C -->|uses| M2
    C -->|calls| M3
    C -->|queries| M4
    M3 --> M4
    M4 --> DB[("PostgreSQL")]
    C -->|selects view + model| V
    V -->|HTML response| U
```

## Database Design

The database design follows these principles:

* **Identity integration.** Users are stored in ASP.NET Core Identity's `AspNetUsers` table, extended with `FullName`, `Major` and `CreatedAtUtc`.
* **Normalization.** Participation is a separate join table (`SessionParticipants`) with a composite primary key; exams and assignments share the `CalendarEvents` table; derived values (session status, task status, participant counts) are computed, not stored.
* **Integrity in the database.** Foreign keys with cascading deletes, the composite key that prevents duplicate participation, check constraints (end after start; capacity 2–50) and a unique index on `(UserId, DedupKey)` for notifications.
* **Time.** All timestamps are stored in UTC as `timestamp with time zone` and converted to the computer's local time for display.
* **Indexes** for the most common queries: sessions by start time and subject, tasks by user and due date, events by user and start time, notifications by user and read state.

The schema is created by one EF Core migration (`InitialCreate`, December 2, 2026). An equivalent idempotent SQL script is provided in `database/schema/nextudy_schema.sql`.

| Table | Purpose | Approx. rows after demo reset |
|---|---|---|
| `AspNetUsers` | Student accounts | 4 |
| `StudySessions` | Study sessions | 19 |
| `SessionParticipants` | Who joined which session | 38 |
| `AcademicTasks` | Private tasks | 18 |
| `CalendarEvents` | Exams, assignments, classes, personal and other events | 36 |
| `Notifications` | In-app notifications and reminders | 2 (more are generated on first use) |
| `AppMetadata` | Demo database marker | 2 |

## Entity Relationship Diagram

```mermaid
%% caption: Entity relationship diagram (Identity role tables omitted)
erDiagram
    AspNetUsers ||--o{ StudySessions : organizes
    AspNetUsers ||--o{ SessionParticipants : joins
    StudySessions ||--o{ SessionParticipants : has
    AspNetUsers ||--o{ AcademicTasks : owns
    AspNetUsers ||--o{ CalendarEvents : owns
    AspNetUsers ||--o{ Notifications : receives
    AspNetUsers {
        text Id PK
        varchar Email UK
        varchar FullName
        varchar Major
    }
    StudySessions {
        int Id PK
        text OrganizerId FK
        varchar Title
        varchar Subject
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
        timestamptz DueDateUtc
        varchar Priority
        bool IsCompleted
    }
    CalendarEvents {
        int Id PK
        text UserId FK
        varchar Title
        varchar EventType
        timestamptz StartTimeUtc
    }
    Notifications {
        int Id PK
        text UserId FK
        varchar Type
        varchar DedupKey
        bool IsRead
    }
```

## System Implementation

**Application start-up** (`Nextudy/Program.cs`). The program reads the connection string (it refuses to start without one), registers the database context, Identity (password and lockout policy), the authentication cookie, global antiforgery validation and the application services. In LocalDemo and Development it applies pending migrations at start-up; in LocalDemo it also seeds demo data. A middleware adds security headers including a Content-Security-Policy that only allows the application's own resources. `Program.cs` also implements maintenance commands used by the scripts: `db migrate`, `db seed`, `db verify` and `db reset --confirm`.

**Study session rules** (`Services/StudySessionService.cs`). Joining runs inside a database transaction that locks the session row (`SELECT … FOR UPDATE`) before counting participants, so two students cannot take the last seat at the same time. A parallel duplicate request from the same student is stopped by the composite primary key and reported as "already a participant". Cancelling a session notifies all participants.

**Reminders** (`Services/NotificationService.cs`). Reminders are computed from the student's real sessions, events and tasks whenever a signed-in page is shown (through the notification bell in the navigation bar). Each candidate has a stable de-duplication key that includes the record id and its date; a unique index guarantees that a reminder is stored only once even if requests run concurrently.

**Time handling** (`Infrastructure/LocalTime.cs`). Form inputs are interpreted in the computer's time zone and converted to UTC for storage; friendly labels such as "Today, 5:00 PM" or "Tomorrow, 9:30 AM" are generated for display.

**Validation.** View models use data annotations and `IValidatableObject` (for example, a session may last at most 12 hours and dates must be realistic). A custom `[DateAfter]` attribute shows "End time must be later than the start time." next to the end-time field. jQuery Validation repeats these checks in the browser, but the server always re-validates.

**Demo support** (`Data/DemoDataSeeder.cs`, `Data/DatabaseMaintenance.cs`). The seeder idempotently creates four fictional students and realistic sessions, tasks and events whose dates are relative to the current day. The reset command refuses to run unless the environment, host, database name and a marker row all identify the dedicated local demo database.

**Local operation.** `compose.yaml` runs PostgreSQL 17 in Docker with the port bound to `127.0.0.1` and a named data volume. The scripts generate a random local database password in a git-ignored `.env` file, wait for the database health check, choose a free web port (5000, or the next free one such as 5050 on macOS) and print the demo accounts.

Code size (excluding generated migration code): about 2,800 lines of C# in the web project, 1,400 lines of Razor markup, and about 1,100 lines of CSS, JavaScript and test code.

## Major Application Features

| Feature | Description |
|---|---|
| Accounts | Registration, login, logout, lockout, profile, password change |
| Dashboard | Greeting, quick actions, statistics, upcoming sessions with Withdraw buttons, pending tasks, exams, assignments, reminders, activity summary |
| Find Sessions | Session cards with status badges and capacity bars; search and four filters |
| Session details | Description, time, location, participant list, Join / Withdraw / Edit / Cancel / Delete depending on role and state |
| My Sessions | Organized, joined and past sessions |
| Tasks | Statistics, tabs (All, Pending, Overdue, Completed), one-click complete/reopen, edit, delete |
| Calendar | Month grid with today highlight, colour legend, previous/next/today navigation, add-event shortcut per day, agenda list |
| Events | Exam, Assignment, Class, Personal, Other with optional end time, course and location |
| Notifications | Unread badge, All/Unread tabs, View, Mark read, Mark all as read |
| Public pages | Home, How It Works, About, Rules, Privacy, Contact |
| Demo mode | Demo Accounts panel, one-click demo sign-in, reset script |

## User Interface Design

The interface keeps the visual identity of the design-phase prototypes: a white and light-blue layout, the blue accent color, the "nextudy" wordmark with a blue "udy", rounded cards and the fox mascot. Fonts (DM Sans and Manrope) are bundled with the application.

![Design-phase prototype of the home page (Nextudy/Prototype Views/HomePageDemoView.png)](../images/prototype-HomePageDemoView.jpg)

![Implemented home page (screenshot of the running application, December 3, 2026)](../images/01-home.jpg)

![Implemented dashboard of the demo student Alex Morgan](../images/08-dashboard.jpg)

Design decisions:

* **Consistent navigation.** Signed-in pages share one top navigation bar (Dashboard, Find Sessions, My Sessions, Calendar, Tasks, Alerts with unread count, Profile, Log out). A collapsible menu is used on narrow screens.
* **Status at a glance.** Colored badges (Open, Full, Cancelled, Pending, Overdue, Completed) and capacity bars communicate state without reading text.
* **Feedback after every action.** Success and error messages appear at the top of the next page; destructive actions ask for confirmation.
* **Accessible forms.** Every field has a label, validation messages appear next to the field, and buttons have descriptive labels.
* **Responsive layout.** Grids collapse to one column below 700 pixels; verified at 390 pixels width.

![Mobile layout of the dashboard at 390 px width](../images/28-mobile-dashboard.jpg)

## Testing Methodology

Testing combined four levels:

1. **Unit tests** (`Nextudy.Tests/UnitTests.cs`, xUnit) for pure rules: session display status, joining window, task status, form validation and time conversion.
2. **Integration tests** (`Nextudy.Tests/IntegrationTests.cs`) that start the real application in memory with `WebApplicationFactory<Program>` and use a real PostgreSQL database (`nextudy_test`, dropped and recreated on each run). They exercise HTTP requests, authorization, antiforgery, database constraints and concurrency.
3. **Browser end-to-end test.** A Playwright script drove Google Chrome (headless, 1280×820 and 390×844 viewports) against the running application in the LocalDemo environment, on freshly reset demo data, following the same workflows as the demo guide. The same run produced the screenshots used in the User Manual.
4. **Manual checks** of persistence across a restart, the SQL scripts, and the reset safety rules.

Test results are recorded as PASS, FAIL, BLOCKED (could not be executed because of an external condition) or NOT TESTED.

## Actual Test Results

All results in this section were produced on December 3, 2026 on macOS (Darwin 27.2) with .NET SDK 10.0.302, Docker 29.6.1, PostgreSQL 17.12 (Docker image) and Google Chrome, with the application at `http://localhost:5050`.

### Build and Start-up

| Check | Result |
|---|---|
| `dotnet build Nextudy.sln` | PASS — 0 warnings, 0 errors |
| `./reset-demo.sh --confirm` then `./start-local.sh` | PASS — application responding; port 5000 busy (AirPlay), 5050 used |
| Database connectivity (migrations applied, demo data present) | PASS |

### Automated Tests

`dotnet test Nextudy.sln`: **36 passed, 0 failed, 0 skipped** (about 5 seconds).

| Group | Tests | Result |
|---|---|---|
| Unit: session display status (6 cases), joining window, task status (4 cases), session form validation (2), register password match, local/UTC round trip | 15 | PASS |
| Session rules: organizer is first participant; cannot join twice; cannot join full/cancelled/started/missing; 12 concurrent joins for 2 seats never exceed capacity; concurrent duplicate joins insert once; database rejects duplicate participation; leave rules; withdraw over HTTP frees the seat | 8 | PASS |
| Notifications: join notifies organizer; repeated and parallel reminder sync creates no duplicates | 1 | PASS |
| Seeding and reset: seeder idempotent and hashes passwords; reset refused outside LocalDemo | 2 | PASS |
| HTTP and security: protected pages redirect to login; register then dashboard for an empty account; wrong password rejected; POST without antiforgery token rejected; other users cannot edit/cancel sessions or see/change tasks and events; task lifecycle; session validation and capacity; demo features disabled outside LocalDemo; no external resources in pages | 10 | PASS |

### Browser End-to-End Test

**42 of 42 checks passed.** The browser console reported only the three intentional HTTP error responses (403 in S12; 404 in S13 and C4). No request was sent to any non-local host.

| ID | Area | Check | Result |
|---|---|---|---|
| A1 | Access | Home page loads with branding | PASS |
| A2 | Access | About, How It Works, Rules, Privacy and Contact pages load | PASS |
| A3 | Access | Protected page redirects to login when signed out | PASS |
| R1 | Accounts | Register a new account and land on an empty dashboard | PASS |
| R2 | Accounts | Duplicate e-mail rejected ("An account with this email already exists…") | PASS |
| R3 | Accounts | Mismatched passwords show "Passwords do not match." | PASS |
| L1 | Accounts | Login page shows the Demo Accounts panel | PASS |
| L2 | Accounts | Wrong password shows "Invalid email or password." | PASS |
| L3 | Accounts | Demo student logs in with e-mail and password | PASS |
| D1 | Dashboard | Dashboard shows greeting, statistics and sections | PASS |
| S1 | Sessions | Browse upcoming sessions (16 cards) | PASS |
| S2 | Sessions | Keyword search "Database" | PASS |
| S3 | Sessions | Availability filter "open" loads (result set not individually verified) | PASS |
| S4 | Sessions | Full session ("Trees & Graph Traversal Drill") shows Full and no Join button | PASS |
| S5 | Sessions | Create session with capacity 3 → participants 1/3 | PASS |
| S6 | Sessions | End before start rejected ("End time must be later than the start time.") | PASS |
| S7 | Sessions | Organizer edits the location | PASS |
| S8 | Sessions | Second student finds the session by search and joins → 2/3 | PASS |
| S9 | Sessions | Join button no longer offered after joining | PASS |
| S10 | Sessions | Withdraw → 1/3, rejoin → 2/3 | PASS |
| S11 | Sessions | My Sessions lists the joined session | PASS |
| S12 | Authorization | Non-organizer opening Edit receives HTTP 403 | PASS |
| S13 | Errors | Unknown session id shows the 404 page | PASS |
| T1 | Tasks | Task statistics shown (1 overdue) | PASS |
| T2 | Tasks | Create a High-priority task → Pending | PASS |
| T3 | Tasks | Mark completed, then reopen | PASS |
| T4 | Tasks | Edit task | PASS |
| T5 | Tasks | Delete task | PASS |
| C1 | Calendar | Month grid with items and today indicator | PASS |
| C2 | Calendar | Next / previous month navigation | PASS |
| C3 | Calendar | Create an Exam event | PASS |
| C4 | Calendar | Open, edit and delete the event (deleted event returns 404) | PASS |
| C5 | Calendar | Joined session appears on the calendar | PASS |
| N1 | Notifications | Reminders listed with unread badge | PASS |
| N2 | Notifications | Mark all as read → unread count 0 | PASS |
| N3 | Notifications | Organizer receives "New participant"; participant receives "Session cancelled" | PASS |
| P1 | Profile | Major updated and still shown after reload | PASS |
| X1 | Persistence | Created session still present after full page reload | PASS |
| X2 | Navigation | All primary navigation links respond with HTTP 200 | PASS |
| X3 | Accounts | Log out returns to the login page | PASS |
| M1 | UI | No horizontal scrolling at 390 px on Dashboard, Sessions, Calendar, Tasks, Notifications | PASS |
| Z1 | Offline | No requests to external hosts | PASS |

The first execution of this test found one genuine defect: on a 390-pixel screen the dashboard was 422 pixels wide because rows with a "Joined" badge and a Withdraw button did not wrap. The CSS in `wwwroot/css/site.css` was corrected and the full test was re-run on freshly reset data with the results above. Two other failures in the first execution were mistakes in the test script itself (it searched the whole page for a deleted title that also appeared in the confirmation message) and were corrected in the script.

### Persistence, Database Scripts and Safety

| Check | Result |
|---|---|
| Stop application **and** PostgreSQL container, start again → data created in the browser test still present (4 demo users + 1 registered user, created session with status Cancelled) | PASS |
| `database/schema/nextudy_schema.sql` applied to an empty scratch database, then the demo data script, then the schema script a second time (no changes) | PASS |
| Reset refused outside LocalDemo (automated test) | PASS |
| Repository search for credentials: no connection string or password in tracked configuration; `.env` ignored by Git | PASS |

### Requirements Traceability

| Requirement | Verified by |
|---|---|
| FR-01 | R1, R2, R3; integration "Register_then_dashboard…" |
| FR-02 | L2, L3, X3; integration "Wrong_password_is_rejected" |
| FR-03 | A3; integration "Protected_pages_redirect_to_login…" |
| FR-04 | D1, R1 |
| FR-05 | S5, S6; integration "Organizer_is_first_participant…", "Session_create_validates…" |
| FR-06 | S1, S2, S3 |
| FR-07 | S4, S8, S9; integration join/concurrency tests |
| FR-08 | S10; integration "Leave_rules", "Participant_can_withdraw…" |
| FR-09 | S7, S12, N3; integration "Students_cannot_edit_or_cancel…" |
| FR-10 | S11 |
| FR-11 | T1–T5; integration "Task_lifecycle_over_http" |
| FR-12 | C1, C2, C5 |
| FR-13 | C3, C4; integration "Students_cannot_see_or_change_other_students_tasks_and_events" |
| FR-14 | N1, N3; integration "Joining_notifies_organizer…" |
| FR-15 | N1, N2 |
| FR-16 | P1 |
| FR-17 | L1; integration "Demo_features_are_disabled_outside_LocalDemo", "Demo_reset_is_refused…" |

### Not Tested or Blocked

| Item | Status | Reason |
|---|---|---|
| Windows PowerShell scripts (`*.ps1`) | NOT TESTED | No PowerShell or Windows machine was available |
| Non-Docker PostgreSQL installation path | NOT TESTED | Documented only |
| Physical offline test (network disconnected) | NOT TESTED | Not performed; the browser test showed zero external requests |
| Change-password form | NOT TESTED in the browser | Not included in the end-to-end script; the profile update was tested |
| Account lockout after 10 failures | NOT TESTED | Configured in `Program.cs`; not exercised |
| Browsers other than Chrome | NOT TESTED | |

No functionality is recorded as FAILED or BLOCKED in the final run.

## Project Challenges

* **Race conditions on the last seat.** Checking capacity and inserting a participant in two steps allows overbooking under concurrent requests. The solution was a row lock inside a transaction plus the composite primary key, verified with a test that sends 12 simultaneous join requests for 2 free seats.
* **Duplicate reminders.** Reminders are generated on page loads, which can happen many times and in parallel. A stable de-duplication key with a unique database index solved this.
* **Port conflicts on the demonstration laptop.** Port 5000 is used by the macOS AirPlay Receiver and port 5432 by a locally installed PostgreSQL. The scripts use port 5433 for the database and automatically fall back to a free web port.
* **Time zones.** Values typed into date-time inputs are local, while comparisons must be consistent; all values are stored in UTC and converted at the edges.
* **Safe and repeatable demonstrations.** Seeded dates must be relative to the presentation day, and resetting must never touch an unrelated database. This led to the idempotent seeder and the multi-check reset.
* **Validation feedback.** Earlier testing found that the "end before start" message was hidden when another field was invalid; it was moved into a property-level `[DateAfter]` validator (recorded in `LOCAL_TEST_REPORT.md`).
* **Responsive layout.** The mobile overflow described in Section 18.3 was found and fixed during final testing.

## Team Contributions

Only information that can be verified from the repository is stated here. The Git history of the `main` branch contains five commits, all dated September 26, 2026:

| Contributor (Git author) | Commits | Verified content of the commits |
|---|---|---|
| Ata Ustundag | 3 | "Initial project" (ASP.NET Core MVC project template); "Idea.md ve Yeni Gelistirme dosyalari eklendi" (idea notes and new development files); "New Prototype Views Added" (prototype images and static HTML prototype) |
| Umut Mert Kutlu | 2 | "Update Nextudy files" (two commits updating project files) |

The complete implementation described in this report (models, services, controllers, views, migration, tests, scripts and documentation) is present in the working copy but had **not yet been committed** to Git at the time of writing, so individual authorship of that work cannot be verified from the repository.

> <span class="placeholder">[To be completed by the team: full list of team members with student IDs; each member's role (e.g., requirements, design, implementation, testing, documentation) and specific contributions; and any use of AI-assisted tools, as required by the course policy.]</span>

## Current Limitations

* Reminders are generated when a signed-in student opens a page; there is no background scheduler and no e-mail, SMS or push delivery.
* All users are assumed to be in the time zone of the computer running the application.
* No e-mail confirmation, no "forgot password" and no external sign-in providers.
* No administrator role, moderation, reporting or chat between participants.
* The system is configured for one local computer; it has not been deployed or load-tested on a server.
* Search has no pagination (maximum 200 results).
* Demo data dates are relative to the day of seeding; the data must be reset before a presentation.
* The Windows scripts have not been executed.

## Future Improvements

1. **Study-partner notifications** — the idea recorded in `Ideas.md`: notify a student on the dashboard when someone they studied with in a previous session hosts a new session.
2. **Background reminders and e-mail delivery** using a hosted service and an e-mail provider, together with e-mail confirmation and password reset.
3. **Online deployment** with HTTPS, a managed PostgreSQL database and per-user time zones.
4. **Session communication** — comments or a short message board on each session.
5. **Moderation** — administrator role, reporting inappropriate sessions.
6. **Calendar export** (iCalendar file) and integration with university course lists.
7. **Pagination and sorting** of search results; accessibility audit with screen readers.

## Conclusion

The Nextudy project produced a working, tested web application that meets its objectives: students can register, organize and join capacity-limited study sessions, manage private academic tasks and events in a combined calendar, and receive in-app reminders, all from a single dashboard. The architecture follows the standard ASP.NET Core MVC structure with a small service layer and enforces its most important rules in both the application and the database. The project followed the Waterfall phases from the initial idea notes and prototypes through implementation, verification and deployment scripts. The final verification — a clean build, 36 passing automated tests, a 42-step browser test, a restart persistence check and a schema script check — shows that the delivered functionality works as described, while the documented limitations identify clear directions for future work.

## References

[1] I. Sommerville, *Software Engineering*, 10th ed. Boston, MA, USA: Pearson, 2016.

[2] W. W. Royce, "Managing the development of large software systems," in *Proc. IEEE WESCON*, 1970, pp. 1–9.

[3] Microsoft, "ASP.NET Core documentation," learn.microsoft.com/aspnet/core.

[4] Microsoft, "Introduction to Identity on ASP.NET Core," learn.microsoft.com/aspnet/core/security/authentication/identity.

[5] Microsoft, "Entity Framework Core documentation," learn.microsoft.com/ef/core.

[6] Npgsql Development Team, "Npgsql Entity Framework Core provider," www.npgsql.org/efcore.

[7] The PostgreSQL Global Development Group, "PostgreSQL 17 documentation," www.postgresql.org/docs/17.

[8] Microsoft, "Prevent Cross-Site Request Forgery (XSRF/CSRF) attacks in ASP.NET Core," learn.microsoft.com/aspnet/core/security/anti-request-forgery.

[9] Docker Inc., "Docker Compose documentation," docs.docker.com/compose.

[10] Nextudy project repository: README.md, DEMO_GUIDE.md, LOCAL_TEST_REPORT.md, and source code, github.com/xataustundag/Nextudy.
