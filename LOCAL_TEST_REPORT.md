# Nextudy: Local Test Report

## Final verification run — 2026-12-03

Machine: macOS (Darwin 27.2), .NET SDK 10.0.302, Docker 29.6.1, `postgres:17.12-alpine`, Google Chrome (headless, Playwright 1.56.1). App URL: http://localhost:5050 (LocalDemo).

| Check | Result |
|---|---|
| `dotnet build Nextudy.sln` | ✅ PASS (0 warnings, 0 errors) |
| `dotnet test Nextudy.sln` | ✅ **36 passed**, 0 failed, 0 skipped ([raw output](Documentation/test-results-dotnet-2026-12-03.txt)) |
| Browser E2E (`Documentation/build/e2e-screenshots.mjs`) on freshly reset data | ✅ **42/42 passed** ([raw results](Documentation/test-results-e2e-2026-12-03.json)); only console errors were the intentional 403/404 responses; zero external requests |
| Defect found by the first E2E run | Dashboard 422 px wide at 390 px viewport (rows with *Joined* badge + *Withdraw* button did not wrap). **Fixed** in `wwwroot/css/site.css`, re-verified (M1 PASS) |
| Persistence: `./stop-local.sh` (app + DB) → `./start-local.sh` | ✅ data created during the E2E run still present |
| `database/schema/nextudy_schema.sql` + `database/demo-data/nextudy_demo_data.sql` on an empty scratch DB, schema re-run | ✅ no errors; idempotent; migration recorded |
| Credential scan of files to be committed | ✅ no real credentials (only the fictional demo password `Demo123!` and a test-only password in `IntegrationTests.cs`) |
| PowerShell scripts, non-Docker PostgreSQL, physical offline test, change-password form, lockout | ⚠️ NOT TESTED |

The full results table and requirements traceability are in `Documentation/Project_Report.pdf`, section 18.

---

## Earlier run — 2026-12-02

**Date:** 2026-12-02
**Machine:** macOS (Darwin 27.2), .NET SDK 10.0.302 / ASP.NET Core runtime 10.0.10, Docker 29.6.1, PostgreSQL `postgres:17.12-alpine`, Google Chrome (headless, via Playwright 1.56.1)
**App URL used:** http://localhost:5050 (port 5000 is occupied by macOS AirPlay Receiver; `start-local.sh` fell back automatically)
**Environment:** `LocalDemo`

Every result below comes from a real run. Nothing is marked "pass" without being executed.

## 1. Build

| Check | Result |
|---|---|
| `dotnet build Nextudy.sln` | ✅ PASS (0 warnings, 0 errors) |
| `./setup-local.sh` from scratch (no `.env`, no container) | ✅ PASS: created `.env`, restored, started PostgreSQL, health check OK, built, migrated, seeded |
| `./start-local.sh` | ✅ PASS: app responding; detected port 5000 busy → used 5050 |
| `./stop-local.sh` / `--keep-db` | ✅ PASS: stopped only the recorded `dotnet Nextudy.dll` PID and the `nextudy-postgres` container |
| `./reset-demo.sh` | ✅ PASS (see §5) |
| PowerShell scripts (`*.ps1`) | ⚠️ **NOT EXECUTED**: PowerShell is not installed on the test machine. Reviewed manually only. |

## 2. Automated tests: `dotnet test Nextudy.sln`

**35 passed, 0 failed, 0 skipped** (≈5 s). Run 4 times in a row with identical results (checks for flaky concurrency tests).

| Group | Tests |
|---|---|
| Unit (15) | session display status (6 cases), joining closes at start, task status (4 cases), session form validation (end before start, capacity, required fields), register password match, local↔UTC round trip |
| Session rules | organizer is first participant + count updates; no double join; cannot join full / cancelled / started / finished / missing; **12 concurrent joins for 2 spots → exactly 2 succeed, 3/3 stored**; 8 concurrent duplicate joins by one user → 1 row; DB composite key rejects a duplicate insert; leave rules (not joined, left, organizer can't leave) |
| Notifications | join notifies organizer; 5 syncs (2 sequential + 3 parallel) create exactly one reminder of each kind |
| Seeding / reset | seeder run twice → identical counts; password hash ≠ plain text; reset refused outside LocalDemo |
| HTTP / security | 6 protected pages redirect to login when signed out; register → dashboard for an empty account (all zeros); duplicate registration message; wrong password message; POST without antiforgery token → 400; other user's session edit/cancel/delete → AccessDenied and data unchanged; other user's task/event view/delete → 404 and data unchanged; task create/complete/reopen/invalid/delete; session validation (past start, end before start, capacity 99) and capacity below current participants rejected; demo panel absent and `/Account/DemoLogin` → 404 outside LocalDemo; no `http(s)://` `src`/`href` in 11 pages |

Integration tests ran against the isolated `nextudy_test` database (dropped and recreated per run). The demo database was never touched by the tests.

## 3. Browser end-to-end run (Chrome, real user flow of DEMO_GUIDE.md)

Final run on freshly reset data: **33/33 checks passed**.

| # | Scenario | Result |
|---|---|---|
| 1 | Home page loads; DM Sans font and mascot load from local files | ✅ |
| 2 | Login page shows "Demo Accounts" (LocalDemo) | ✅ |
| 3 | Wrong password → "Invalid email or password." | ✅ |
| 4 | "Sign In as Demo Student (Alex Morgan)" → dashboard with DB stats | ✅ |
| 5 | Browse sessions lists seeded sessions (8 upcoming) | ✅ |
| 6 | Full session shows **Full**, no Join button | ✅ |
| 7 | Create a Software Engineering session, cap 3 → 1/3 | ✅ |
| 8 | Server rejects end time before start (client validation disabled for this check) | ✅ |
| 9 | Log out → login page; `/Tasks` when signed out → redirect to login | ✅ |
| 10 | Sarah logs in with email + password | ✅ |
| 11 | Search finds the new session | ✅ |
| 12 | Join → "You joined…", count **2/3** | ✅ |
| 13 | Duplicate join by direct POST → "already a participant", count stays 2/3 | ✅ |
| 14 | Create task → Pending; complete → Completed; overdue tasks shown red | ✅ |
| 15 | Calendar shows month, 20+ DB items; next/previous month navigation | ✅ |
| 16 | Create exam event → on calendar; edit title; delete | ✅ |
| 17 | Notifications list reminders; "Mark all as read" clears badge | ✅ |
| 18 | Sarah opening Edit of Alex's session → **403 Access denied** | ✅ |
| 19 | Leave session → count back to **1/3** | ✅ |
| 20 | Mobile (390 px): no horizontal scroll on login, dashboard, sessions, details, calendar, tasks, notifications, profile, create, home; menu toggle works | ✅ |
| 21 | **Zero requests to non-localhost hosts** during the whole run | ✅ |
| 22 | No browser console errors (other than the intentional 403 in #18) | ✅ |

Earlier runs found and fixed: (a) unsized inline SVG icons rendered huge inside alerts; (b) "end before start" was hidden whenever another field was invalid (moved to a property-level `[DateAfter]` validator); (c) two test-script mistakes (redirect consumed a flash message; non-unique test data).

## 4. Persistence

| Check | Result |
|---|---|
| Records created in the browser are still there after a refresh | ✅ (part of the E2E run) |
| `./stop-local.sh` (app **and** PostgreSQL container stopped) → `./start-local.sh` → the 4 sessions and the task created in earlier runs are still in the database | ✅ |
| Running the seeder 3 times → counts unchanged (4 users, 11 sessions, 27 participants, 18 tasks, 36 events) | ✅ |

## 5. Demo reset safety

| Check | Result |
|---|---|
| Typing anything other than `RESET` → "Cancelled. Nothing was changed." | ✅ |
| App command with database `nextudy_test` → refused ("not the dedicated demo database") **before any database access** | ✅ |
| App command in `Development` environment → refused | ✅ |
| `db reset` without `--confirm` → refused | ✅ |
| Real reset → verify OK, tables emptied and reseeded, IDs restart at 1 | ✅ |
| Unrelated Docker volume `modernportfolio_postgres_data` and the Homebrew PostgreSQL on 5432 untouched | ✅ |

## 6. Security checks

| Check | Result |
|---|---|
| Passwords stored as ASP.NET Identity PBKDF2 hashes (`AQAAAAIAAYag…`), never plain text | ✅ (queried the DB) |
| Cross-user authorization for sessions, tasks, events | ✅ (integration tests + browser) |
| Antiforgery on all POST forms (global filter) | ✅ |
| Demo login and Demo Accounts panel unavailable outside LocalDemo | ✅ |
| PostgreSQL port bound to `127.0.0.1` only (`docker port` → `127.0.0.1:5433`) | ✅ |
| App bound to `localhost` (Kestrel listening on 127.0.0.1 and ::1 only) | ✅ |
| No DB password in tracked files (`.env` git-ignored; `appsettings*.json` contain no connection string) | ✅ |
| Error pages hide stack traces / connection strings in LocalDemo | ✅ (friendly 404 / 403 / 500 / 503 pages) |

## 7. Offline operation

| Check | Result |
|---|---|
| All CSS, JS, fonts, images served from `wwwroot` | ✅ |
| Browser run recorded zero external requests | ✅ |
| CSP restricts resources to `'self'` | ✅ |
| Test with the network physically disconnected | ⚠️ **Not performed**: the test machine's network could not be safely disabled in this session. The checks above show no runtime dependency on the internet; Docker only needs the image once. |

## 8. Not tested / open items

* PowerShell scripts on Windows (not executed).
* Physical offline test (see §7).
* Non-Docker PostgreSQL path (`NEXTUDY_USE_DOCKER=false`): documented, but not run end-to-end.
* Port 5000 itself: occupied on this Mac, so the fallback (5050) was used throughout.
