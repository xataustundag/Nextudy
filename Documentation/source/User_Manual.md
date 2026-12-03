---
title: Nextudy User Manual
subtitle: A Step-by-Step Guide for Students
header: Nextudy User Manual
institution:
  - Cleveland State University
  - Course Project
  - CIS 434 / CIS 534 / EEC 521 — Software Engineering, Fall 2026
cover:
  - Version 1.0 — December 3, 2026
  - "Team: Ata Yigit Uzay Ustundag (CSU ID 2746300) · Umut Mert Kutlu (CSU ID 2949341)"
  - For students using Nextudy in a web browser
  - All screenshots were taken from the running application on December 3, 2026
note: Editable source&#58; Documentation/source/User_Manual.md
---

## Introduction to Nextudy

Nextudy is a website for university students. It helps you study together with classmates and keep track of your own academic work in one place.

With Nextudy you can:

* find study sessions that other students have organized for your courses and join them;
* organize your own study sessions and see who is coming;
* keep a private to-do list of academic tasks with deadlines;
* see your sessions, exams, assignments, classes and task deadlines on one monthly calendar;
* receive reminders inside the website before important dates.

You do not need any programming knowledge to use Nextudy. You only need a web browser such as Google Chrome, Microsoft Edge, Mozilla Firefox or Safari.

**Words used in this manual**

| Word | Meaning |
|---|---|
| Study session | A planned meeting for studying a subject at a certain place and time |
| Organizer | The student who created a study session |
| Participant | A student who joined a study session (the organizer is also counted) |
| Task | A personal to-do item with a deadline, such as homework |
| Event | A personal calendar entry: Exam, Assignment, Class, Personal or Other |
| Notification / Alert | A reminder or message shown inside Nextudy |

## Application Purpose

Nextudy was created as a Software Engineering course project at Cleveland State University to solve a common student problem: study groups are usually organized through scattered messages, and personal deadlines are kept somewhere else. Nextudy brings both together. It makes sure that study sessions never have more students than the organizer allowed, and it reminds you about upcoming sessions, exams, assignments and tasks.

## System Access

### Opening Nextudy

Nextudy runs on the computer where it was installed (for example, the presenter's laptop during the class demonstration). The person who installed it starts it and tells you the address.

1. Open your web browser.
2. Type the address into the address bar and press **Enter**. The usual address is **http://localhost:5000**. On many Mac computers it is **http://localhost:5050** instead; the start program shows the correct address.
3. The Nextudy home page appears.

![Nextudy home page](../images/01-home.jpg)

The public pages **How It Works**, **About**, **Rules**, **Privacy** and **Contact** can be opened from the top menu or from the links at the bottom of every page without an account.

![The "How It Works" page explains the main steps](../images/02-how-it-works.jpg)

### Demo Accounts

In the demonstration version, four fictional student accounts are ready to use. They all share the password **Demo123!**.

| Student | E-mail |
|---|---|
| Alex Morgan | alex@nextudy.demo |
| Sarah Wilson | sarah@nextudy.demo |
| Michael Chen | michael@nextudy.demo |
| Emma Davis | emma@nextudy.demo |

These accounts contain example sessions, tasks and events so you can try every feature immediately.

## Account Registration

To create your own account:

1. On the home page, click **Sign up** in the top-right corner (or **Create an account** on the login page).
2. Enter your **Full name**.
3. Enter your **School email**. Each e-mail address can be used for only one account.
4. Optionally enter your **Major**.
5. Create a **Password**. It must have at least 8 characters and contain at least one capital letter, one small letter and one number (for example, `Student123`). Click **Show** to see what you typed.
6. Type the same password again in **Confirm password**.
7. Click **Create account**.

![Registration form](../images/03-register.jpg)

If everything is correct, you are signed in automatically and see your new, empty dashboard with the message "Welcome to Nextudy, … ! Your account is ready."

![The dashboard of a newly registered student](../images/04-dashboard-new-user.jpg)

If something is wrong, a red message appears under the field. For example, if the two passwords are different you see "Passwords do not match."

![A registration error message](../images/05-register-error.jpg)

## Login and Logout

### Logging In

1. Click **Log in** in the top menu.
2. Enter your **School email** and **Password**.
3. Optionally tick **Keep me signed in** if you are on your own computer.
4. Click **Log in**. Your dashboard opens.

![Login page with the Demo Accounts panel](../images/06-login.jpg)

**Quick demo sign-in.** In the demonstration version, the login page also shows a **Demo Accounts** box. Click **Sign In as Demo Student (Alex Morgan)**, or the **Sign in** button next to any demo student, to sign in with one click.

If the e-mail or password is wrong, the message "Invalid email or password." appears. After 10 wrong attempts in a row, the account is locked for one minute.

![Wrong password message](../images/07-login-error.jpg)

### Logging Out

1. Click **Log out** at the right end of the top menu.
2. The login page appears with the message "You have been logged out."

If you do nothing for 8 hours, you are signed out automatically.

## Dashboard Overview

The dashboard is the first page after you log in. You can always return to it by clicking **Dashboard** or the **nextudy** logo.

![The dashboard of the demo student Alex Morgan](../images/08-dashboard.jpg)

The dashboard contains:

1. **Greeting and summary** — for example, "Good afternoon, Alex! You have 4 upcoming sessions, 4 pending tasks and 1 overdue and 3 exams in the next 30 days."
2. **Quick action buttons** — Find Study Sessions, Create Study Session, View Calendar, Add Task.
3. **Statistics** — number of upcoming sessions, pending tasks, overdue tasks and completed tasks.
4. **My upcoming study sessions** — sessions you organize (marked **Organizer**) or joined (marked **Joined**, with a **Withdraw** button).
5. **Pending tasks** — overdue tasks are shown in red; click the circle to mark a task as done.
6. **Reminders** — the newest notifications; click **All** to open the full list.
7. **Upcoming exams and assignments** and an **Activity summary** (task completion percentage, tasks completed this week, sessions organized and attended).

The top menu is available on every page: **Dashboard**, **Find Sessions**, **My Sessions**, **Calendar**, **Tasks**, **Alerts** (with the number of unread notifications), **Profile** and **Log out**. On a phone, tap **Menu ☰** to open it.

![Dashboard on a mobile phone screen](../images/28-mobile-dashboard.jpg)

## Browsing Study Sessions

1. Click **Find Sessions** in the top menu.
2. Upcoming sessions appear as cards, earliest first.

![Find a study session page](../images/09-sessions.jpg)

Each card shows:

* the course code and a status badge: **Open** (seats available), **Full**, **In progress**, **Completed** or **Cancelled**;
* the title and subject;
* a short description;
* the date and time, the length, and the location;
* a bar showing how many seats are taken (for example "3 / 8 students — 5 spots open");
* the organizer's name;
* buttons: **Join**, **Withdraw** (if you joined), and **Details**.

Click the title or **Details** to see the full session page with the list of participants.

## Searching and Filtering Sessions

The box at the top of the **Find Sessions** page lets you narrow the list.

1. **Search** — type a word from the title, subject, course code or description (for example `Database` or `CIS 430`).
2. **Subject** — choose one subject, such as *Database Systems*.
3. **Date** — choose a day to see only sessions starting on that day.
4. **Availability** — *Any*, *Open* (seats available) or *Full*.
5. **Show** — *Upcoming* (default), *Past* (finished or cancelled) or *All*.
6. Click **Search**.
7. To remove all filters, click **Clear**.

![Search results for "Database"](../images/10-sessions-search.jpg)

The number of sessions found is shown above the cards. If nothing matches, a message suggests creating a session instead.

## Creating Study Sessions

1. Click **Create Study Session** (on the Find Sessions page or the dashboard).
2. Fill in the form:
   * **Title** — 3 to 120 characters, for example *Software Engineering Final Review*.
   * **Subject** — choose from the list or type your own.
   * **Course code** (optional) — for example *CIS 493*.
   * **Location** — choose from the list or type, for example *CSU Student Center*.
   * **Starts** and **Ends** — the form suggests tomorrow from 4:00 PM to 6:00 PM. The start must be in the future, the end must be after the start, and a session can last at most 12 hours.
   * **Maximum students (including you)** — between 2 and 50. You count as one of them.
   * **Description** (optional) — what you will cover and what to bring.
3. Click **Create session**.

![Creating a study session](../images/12-session-create.jpg)

The session page opens. You are listed as **Organizer** and the participant count starts at 1 (you).

![A new session seen by its organizer](../images/13-session-details-organizer.jpg)

If a field is wrong, Nextudy explains the problem next to the field, for example "End time must be later than the start time."

![Validation message for an end time before the start time](../images/14-session-validation.jpg)

### Managing Your Own Session (Organizer Only)

Only the organizer sees these buttons on the session page:

* **Edit** — change the details. The maximum number of students cannot be set lower than the number of students who already joined.
* **Cancel Session** — the session stays visible with the status **Cancelled**, nobody can join it any more, and every participant receives a "Session cancelled" notification. Confirm with **OK** in the dialog.
* **Delete** — opens a confirmation page. **Delete permanently** removes the session and its participant list; **Keep session** goes back. Cancelling is recommended if people have already joined, because they are informed.

![A cancelled session](../images/26-session-cancelled.jpg)

## Joining and Leaving Study Sessions

### Joining a Session

1. Find the session (see Sections 7 and 8).
2. Click **Join** on the card, or open **Details** and click **Join Session**.
3. The message "You joined the study session." appears. The participant count increases and your name appears in the participant list. The session is now on your dashboard, in **My Sessions** and on your calendar.

![After joining a session: 2 of 3 seats taken](../images/15-session-joined.jpg)

You cannot join a session when:

* it is **Full** — the message "This session is full. No spots are left." appears and no Join button is shown;
* it has already **started** or **ended**;
* it was **cancelled**;
* you have **already joined** it.

![A full session has no Join button](../images/11-session-full.jpg)

The organizer receives a "New participant" notification when you join.

### Leaving (Withdrawing from) a Session

1. Click **Withdraw** on the session card or the dashboard, or **Withdraw from Session** on the session page.
2. Confirm with **OK**.
3. The message "You withdrew from the study session. Your spot is now open for other students." appears and the seat becomes free immediately.

You can withdraw until the session ends. Organizers cannot withdraw from their own session; they cancel it instead.

### My Sessions

Click **My Sessions** in the top menu to see three lists: sessions you **organize**, sessions you **joined**, and **past** sessions.

![My Sessions page](../images/16-my-sessions.jpg)

## Managing Academic Tasks

Tasks are your private to-do items. Other students cannot see them.

![Tasks page with Pending, Overdue and Completed counts](../images/19-tasks.jpg)

### Adding a Task

1. Click **Tasks** in the top menu, then **Add Task** (or **Add Task** on the dashboard).
2. Enter a **Title** (2–150 characters), for example *Prepare Software Engineering presentation*.
3. Optionally enter a **Course**.
4. Choose a **Priority**: Low, Medium or High.
5. Check the **Deadline** (the form suggests two days from today at 11:59 PM).
6. Optionally add a **Description**.
7. Click **Add task**. The task appears with a blue **Pending** label.

![Adding a task](../images/20-task-create.jpg)

### Completing, Editing and Deleting Tasks

* **Complete:** click the empty circle to the left of the task. The label turns green (**Completed**) and the title is crossed out. Click the circle again to reopen the task.
* **Edit:** click the task title or **Edit**, change the fields, and click **Save changes**.
* **Delete:** click **Delete** and confirm with **OK**.

![A completed task](../images/21-task-completed.jpg)

### Task Status

| Status | Meaning |
|---|---|
| Pending (blue) | Not done yet and the deadline has not passed |
| Overdue (red) | Not done and the deadline has passed — Nextudy sets this automatically |
| Completed (green) | You marked it as done |

Use the tabs **All**, **Pending**, **Overdue** and **Completed** (or click the statistic boxes) to filter the list.

## Using the Calendar

Click **Calendar** in the top menu.

![The monthly calendar](../images/22-calendar.jpg)

1. The current month is shown; today is highlighted with a blue circle.
2. Each entry shows its time and title, in a color that matches its type (see the legend above the calendar):
   * **Study session** — blue (sessions you organize or joined);
   * **Exam** — red; **Assignment** — orange; **Task deadline** — green; **Class** — teal; **Personal** — purple; **Other** — gray.
3. Click **← Previous** or **Next →** to change the month, and **Today** to return to the current month.
4. Click an entry to open it (a session, a task or an event).
5. Below the grid, the **agenda** lists every entry of the month in order.

Completed tasks and cancelled sessions are shown crossed out.

### Adding a Calendar Event

1. Click **Add Event** (or the **+** that appears when you point at a day).
2. Enter a **Title**, for example *Networks Quiz*.
3. Choose the **Type**: Exam, Assignment, Class, Personal or Other.
4. Optionally enter the **Course**.
5. Choose **Starts / due**. Optionally choose **Ends** (must be after the start).
6. Optionally enter a **Location** and **Description**.
7. Click **Add to calendar**. The event appears on the calendar.

![Adding an exam to the calendar](../images/23-event-create.jpg)

### Viewing, Editing and Deleting an Event

1. Click the event on the calendar.
2. The event page shows all details.
3. Click **Edit** to change it and **Save changes**, or **Delete** and confirm with **OK** to remove it.

![An event page with Edit and Delete buttons](../images/24-event-details.jpg)

## Managing Reminders and Notifications

Nextudy shows reminders **inside the website only**. It does not send e-mails, text messages or phone notifications.

### When Reminders Appear

| Reminder | When |
|---|---|
| Upcoming study session | A session you organize or joined starts within 24 hours |
| Upcoming exam | An exam event is within 3 days |
| Assignment due soon | An assignment event is due within 3 days |
| Upcoming event | A class, personal or other event starts within 24 hours |
| Task due soon | An unfinished task is due within 24 hours |
| Task overdue | An unfinished task has passed its deadline |
| New participant | Someone joined a session you organize |
| Session cancelled | The organizer cancelled a session you joined |

Reminders are created when you open Nextudy pages, so you see them the next time you use the website. Each reminder appears only once.

### Reading Notifications

1. The red number next to **Alerts** in the top menu shows how many notifications are unread.
2. Click **Alerts** to open the notifications page.
3. Click **View** to open the related session, event or task (this also marks the notification as read).
4. Click the check mark button to mark one notification as read.
5. Click **Mark all as read** to clear all unread notifications.
6. Use the **Unread** tab to see only unread notifications.

![Notifications page](../images/25-notifications.jpg)

### Profile

Click **Profile** to see your statistics (sessions organized and joined, tasks completed, member since), change your **Full name** and **Major**, and click **Save profile**, or change your password (enter the current password and the new password twice, then click **Change password**).

![Profile page](../images/27-profile.jpg)

## Error Messages

| Message | What it means | What to do |
|---|---|---|
| Invalid email or password. | The e-mail or password is wrong | Check for typing mistakes and Caps Lock |
| Too many failed attempts. This account is locked for one minute. | 10 wrong passwords in a row | Wait one minute and try again |
| An account with this email already exists. Try logging in instead. | The e-mail is already registered | Log in, or use another e-mail |
| Passwords do not match. | The two password fields are different | Type the same password twice |
| Password must be at least 8 characters. / Passwords must have at least one digit / uppercase / lowercase | The password is too weak | Use 8+ characters with a capital letter, a small letter and a number |
| End time must be later than the start time. | The end is before the start | Correct the times |
| The start time must be in the future. | You chose a past start time for a new session | Choose a later time |
| A study session can last at most 12 hours. | The session is too long | Shorten it |
| Capacity must be between 2 and 50 students (including you). | Invalid maximum number of students | Enter a number from 2 to 50 |
| … students have already joined. Capacity cannot be lower than that. | You tried to reduce capacity below the number of participants | Choose a larger number |
| This session is full. No spots are left. | No free seats | Choose another session |
| You are already a participant in this session. | You joined before | No action needed |
| Joining is closed because the session has already started. | The session started | Choose another session |
| This session was cancelled and cannot be joined. / This session has already ended. | The session is not available | Choose another session |
| Organizers cannot withdraw from their own session. Cancel it instead. | You are the organizer | Use **Cancel Session** |
| Access denied | You tried to change something that belongs to another student | Only the organizer can edit, cancel or delete a session |
| Page not found | The page or record does not exist (it may have been deleted) | Go back to the dashboard |
| Database unavailable | The database of the local installation is not running | Ask the person who runs Nextudy to start it (Section 16) |

![The "Access denied" page](../images/17-access-denied.jpg)

![The "Page not found" page](../images/18-not-found.jpg)

## Frequently Asked Questions

**Do I need to install anything?**
No. You only need a web browser. The person who runs Nextudy installs it once on their computer.

**Can other students see my tasks and calendar events?**
No. Tasks, calendar events and notifications are private. Other students see only the study sessions you organize or join, and your name and major in participant lists.

**Does the organizer count toward the maximum number of students?**
Yes. A session with a maximum of 3 students has room for the organizer and two other students.

**Why can't I join a session?**
It is full, cancelled, already started or finished, or you have already joined it. The session page explains the reason.

**Can I join a session after it has started?**
No. Joining closes at the start time. You can still withdraw until it ends.

**Will I get reminders by e-mail?**
No. Reminders are shown only inside Nextudy, under **Alerts** and on the dashboard.

**I forgot my password. What can I do?**
There is no "forgot password" e-mail in this version. If you are still signed in, change it on the **Profile** page. For the demo accounts, the password is always `Demo123!`.

**Why are the times shown in my local time?**
Nextudy shows all times in the time zone of the computer it runs on.

**Why did the demo data change?**
The demonstration data can be reset by the presenter. A reset restores the original examples with dates relative to the current day and removes anything added since.

**Can I use Nextudy on my phone?**
Yes, the pages adapt to small screens. Use **Menu ☰** to open the navigation. The phone must be able to reach the computer running Nextudy.

## Troubleshooting

| Problem | Solution |
|---|---|
| The page does not open ("This site can't be reached") | Check the address and port number (5000 or 5050). Nextudy may not be running: the person who runs it should start it with `./start-local.sh` (Mac/Linux) or `.\start-local.ps1` (Windows) and read the address it prints. |
| "Database unavailable" page | The database is stopped. Start Nextudy again with the start script and refresh the page. |
| I am sent back to the login page | You were signed out (log out, 8 hours of inactivity, or a demo reset). Log in again. |
| The demo sign-in button shows "Demo sign-in failed" | The demo data must be recreated: `./reset-demo.sh` (Mac/Linux) or `.\reset-demo.ps1` (Windows). |
| Dates in the demo look old | Reset the demo data shortly before the demonstration with the reset script. |
| A button does nothing after I click it | Some actions ask for confirmation in a small dialog; click **OK**. If the page is old, refresh it (F5 or Cmd+R) and try again. |
| "Bad request" after submitting a form | The page was open for a long time or you logged in elsewhere. Refresh the page and submit again. |
| The menu is missing on my phone | Tap **Menu ☰** at the top right. |
| Something still does not work | Ask the person who runs Nextudy to check the log file `.nextudy/app.log` and the Troubleshooting section of the Developer Guide. |
