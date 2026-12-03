# Nextudy: Demo Presentation Guide (5–7 minutes)

A repeatable script for the Software Engineering class presentation. Every step was run end-to-end in a real browser (see LOCAL_TEST_REPORT.md).

## Before class (2 minutes, can be done earlier)

```bash
./reset-demo.sh --confirm   # fresh demo data with dates relative to today
./start-local.sh            # prints the URL, normally http://localhost:5000 (5050 on macOS if AirPlay uses 5000)
```

* Open the printed URL in a browser. Optionally use a private window so no old login is remembered.
* Zoom the browser to 110–125% so the room can read it.
* Internet is **not** required.

## Demo accounts (password for all: `Demo123!`)

| Student | Email | Role in the story |
|---|---|---|
| Alex Morgan | alex@nextudy.demo | hosts a new Software Engineering session |
| Sarah Wilson | sarah@nextudy.demo | finds and joins Alex's session |
| Michael Chen | michael@nextudy.demo | optional: fills the session to show the "Full" rule |
| Emma Davis | emma@nextudy.demo | optional: tries to join the full session |

## Script

| # | Action | Sample input | Expected result | Say |
|---|---|---|---|---|
| 1 | Open the URL | — | Home page with the fox mascot, "Make progress feel possible. Together." The **Local demo** tag is in the header. | "Nextudy runs entirely on this laptop: ASP.NET Core MVC with PostgreSQL in Docker." |
| 2 | Click **Log in**, then **Sign In as Demo Student (Alex Morgan)** | — | Dashboard: "Good morning/afternoon, Alex!" plus a green "Signed in as demo student" message | "The Demo Accounts box only exists in the LocalDemo environment." |
| 3 | Show the dashboard | — | Stats (upcoming sessions, pending / overdue / completed tasks), upcoming sessions, pending tasks with one red **Overdue** task, exams, assignments, reminders, activity summary | "Every number comes from the database, nothing is hard-coded." |
| 4 | Click **Find Sessions** | Type `Database` in Search, then click **Clear** | Session cards with Open / Full badges and capacity bars. *Trees & Graph Traversal Drill* is **Full 3/3** | "Search and filters for subject, date and availability are server-side." |
| 5 | Click **Create Study Session** | Title `Software Engineering Final Review` · Subject `Software Engineering` · Course `CIS 493` · Location `CSU Student Center` · keep tomorrow 4:00–6:00 PM · Max students `3` · Description `UML diagrams, testing and project management review.` → **Create session** | Details page, status **Open**, Participants **1 / 3**, Alex listed as Organizer | "The organizer counts as the first participant. End time must be after start, and capacity is 2–50." *(Optional: set the end time before the start to show the validation message.)* |
| 6 | Click **Log out** | — | Login page, "You have been logged out." | |
| 7 | Sign in as Sarah **with the form** | `sarah@nextudy.demo` / `Demo123!` | Sarah's dashboard | "This is the normal Identity login with hashed passwords." *(Optional: first type a wrong password to show "Invalid email or password.")* |
| 8 | **Find Sessions**, search for `Final Review` | `Final Review` | Alex's new session appears | |
| 9 | Open it and click **Join Session** | — | "You joined the study session." | |
| 10 | Point at the participant count | — | **2 / 3**, "1 open", Sarah listed | "Joins are checked on the server under a database lock, so two people can't take the last seat at the same time, and a student can't join twice." |
| 11 | Click **Tasks**, then **Add Task** | Title `Prepare Software Engineering presentation` · Course `Software Engineering` · keep the default deadline · Priority `High` → **Add task** | Task appears with a blue **Pending** badge | "Tasks are private to each student." |
| 12 | Click the circle next to the task | — | Badge turns green **Completed**, title crossed out. Clicking again reopens it | "Overdue is calculated from the deadline. See the red overdue task." |
| 13 | Click **Calendar** | Click **Next →**, then **Today** | Month grid with today highlighted and colour-coded items: sessions (blue), exams (red), assignments (orange), task deadlines (green), class (teal), personal (purple) | "The calendar reads sessions and tasks through their relationships; nothing is duplicated." |
| 14 | Point at the joined session and upcoming items | Click the **Final Review** item | Opens the session Sarah joined. The agenda under the grid lists the month | *(Optional: **Add Event** → `Networks Quiz` · type Exam → it appears on the calendar; open it to Edit/Delete.)* |
| 15 | Click **Alerts** (bell with red count) | Click **Mark all as read** | Reminders for upcoming session, exam, assignment, task due/overdue, and "New participant". The info box says reminders are **in-app only** | "No e-mail or SMS service is involved. The reminders are generated from the student's real records and de-duplicated." |
| 16 | *(If asked)* Show persistence | In the terminal: `./stop-local.sh` then `./start-local.sh`; refresh the browser and sign in as Sarah again | The joined session, the new task and its completed state are all still there | "Data is stored in PostgreSQL in a Docker volume." |

### Optional extras (≈1 minute)

* **Full session rule:** sign in as Michael (demo button) → join *Software Engineering Final Review* → **3 / 3 Full**. Sign in as Emma → the session shows "This session is full." and there is no Join button.
* **Authorization:** as Sarah, open `/StudySessions/Edit/<id of Alex's session>` → **403 Access denied**.
* **Organizer tools:** as Alex, open the session → **Edit** / **Cancel Session** (participants get a "Session cancelled" notification) / **Delete**.

## Expected seeded data (after a reset)

* **Alex:** 4 upcoming sessions (organizer of *UML & Design Patterns Review*; joined *Final Exam Study Marathon* (starts in a few hours), *SQL Joins*, *Functional Programming*), 7 tasks (1 overdue, 2 completed), exams in 2, 7 and 12 days, assignments in 1, 5 and 10 days, a class tomorrow, an advisor meeting.
* **Sarah:** organizer of *SQL Joins*, *Integration Techniques* and a cancelled *Sprint Planning Practice*; joined *Trees & Graph Traversal Drill* (full) and others.
* **Sessions:** 19 in total: 11 scenario sessions (8 upcoming: open, partially filled, one full; 2 completed; 1 cancelled) plus 8 open "joinable" sessions organized by Michael and Emma.

## If something goes wrong

| Symptom | Fix (≤ 30 s) |
|---|---|
| Page says "Database unavailable" | `./start-local.sh` |
| Demo button says sign-in failed | `./reset-demo.sh --confirm` |
| Wrong port / page not found | Use the URL printed by `./start-local.sh` |
| Need a clean slate | `./reset-demo.sh --confirm`, then sign in again |
