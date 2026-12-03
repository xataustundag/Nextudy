using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Nextudy.Infrastructure;
using Nextudy.Models;

namespace Nextudy.Data;

/// <summary>
/// Creates fictional demo accounts and realistic academic data. Idempotent: every step checks what already exists,
/// so running it on every start never duplicates users, sessions, tasks, events or notifications.
/// Dates are relative to "today" at seed time; run the reset script to refresh them before a presentation.
/// </summary>
public class DemoDataSeeder(ApplicationDbContext db, UserManager<ApplicationUser> users, TimeProvider clock, ILogger<DemoDataSeeder> logger)
{
    private DateTime _nowUtc;
    private DateTime _todayLocal;

    public async Task SeedAsync(string password, CancellationToken ct = default)
    {
        _nowUtc = clock.GetUtcNow().UtcDateTime;
        _todayLocal = LocalTime.TodayLocal(_nowUtc);

        var accounts = new Dictionary<string, ApplicationUser>();
        foreach (var a in DemoOptions.Accounts)
            accounts[a.Email.Split('@')[0]] = await EnsureUserAsync(a, password);

        var alex = accounts["alex"].Id;
        var sarah = accounts["sarah"].Id;
        var michael = accounts["michael"].Id;
        var emma = accounts["emma"].Id;
        var demoIds = accounts.Values.Select(u => u.Id).ToList();

        if (!await db.StudySessions.AnyAsync(s => demoIds.Contains(s.OrganizerId), ct))
        {
            SeedSessions(alex, sarah, michael, emma);
            await db.SaveChangesAsync(ct);
            logger.LogInformation("Seeded demo study sessions");
        }

        var added = await SeedJoinableSessionsAsync(michael, emma, ct);
        if (added > 0)
        {
            await db.SaveChangesAsync(ct);
            logger.LogInformation("Seeded {Count} open demo sessions to join", added);
        }

        if (!await db.AcademicTasks.AnyAsync(t => demoIds.Contains(t.UserId), ct))
        {
            SeedTasks(alex, sarah, michael, emma);
            await db.SaveChangesAsync(ct);
            logger.LogInformation("Seeded demo tasks");
        }

        if (!await db.CalendarEvents.AnyAsync(e => demoIds.Contains(e.UserId), ct))
        {
            SeedEvents(demoIds);
            await db.SaveChangesAsync(ct);
            logger.LogInformation("Seeded demo calendar events");
        }

        if (!await db.Notifications.AnyAsync(n => demoIds.Contains(n.UserId) && n.DedupKey.StartsWith("demo-seed:"), ct))
        {
            await SeedActivityNotificationsAsync(alex, sarah, ct);
            await db.SaveChangesAsync(ct);
        }

        await SetMetadataAsync("environment", DemoOptions.EnvironmentName, ct);
        await SetMetadataAsync("demo-seeded-at-utc", _nowUtc.ToString("O"), ct);
        await db.SaveChangesAsync(ct);
    }

    private async Task<ApplicationUser> EnsureUserAsync(DemoAccount account, string password)
    {
        var user = await users.FindByEmailAsync(account.Email);
        if (user is not null) return user;

        user = new ApplicationUser
        {
            UserName = account.Email,
            Email = account.Email,
            EmailConfirmed = true,
            FullName = account.FullName,
            Major = account.Major,
            CreatedAtUtc = _nowUtc
        };
        var result = await users.CreateAsync(user, password); // Identity hashes the password (PBKDF2); plain text is never stored.
        if (!result.Succeeded)
            throw new InvalidOperationException($"Could not create demo user {account.Email}: {string.Join("; ", result.Errors.Select(e => e.Description))}");
        logger.LogInformation("Created demo account {Email}", account.Email);
        return user;
    }

    /// <summary>Local wall-clock time "dayOffset days from today at hour:minute", converted to UTC.</summary>
    private DateTime At(int dayOffset, int hour, int minute = 0) =>
        LocalTime.ToUtc(_todayLocal.AddDays(dayOffset).AddHours(hour).AddMinutes(minute));

    /// <summary>A time "hours from now", rounded up to the next half hour.</summary>
    private DateTime FromNow(double hours)
    {
        var t = _nowUtc.AddHours(hours);
        var rounded = new DateTime(t.Year, t.Month, t.Day, t.Hour, t.Minute >= 30 ? 30 : 0, 0, DateTimeKind.Utc);
        return rounded < t ? rounded.AddMinutes(30) : rounded;
    }

    private void SeedSessions(string alex, string sarah, string michael, string emma)
    {
        StudySession S(string organizer, string title, string subject, string? code, string location, DateTime start, double hours, int cap, string description, params string[] others)
        {
            var s = new StudySession
            {
                OrganizerId = organizer, Title = title, Subject = subject, CourseCode = code, Location = location,
                StartTimeUtc = start, EndTimeUtc = start.AddHours(hours), MaxParticipants = cap,
                Description = description, CreatedAtUtc = _nowUtc.AddDays(-10)
            };
            s.Participants.Add(new SessionParticipant { UserId = organizer, JoinedAtUtc = s.CreatedAtUtc });
            foreach (var o in others) s.Participants.Add(new SessionParticipant { UserId = o, JoinedAtUtc = _nowUtc.AddDays(-5) });
            db.StudySessions.Add(s);
            return s;
        }

        // Starts within the next 24 hours -> drives the "upcoming session" reminder.
        S(michael, "Final Exam Study Marathon", "Software Engineering", "CIS 493", "CSU Student Center", FromNow(4), 2, 8,
            "Walk through every lecture topic before the final: requirements, UML, testing and project management.", alex, sarah);
        // Partially occupied.
        S(alex, "UML & Design Patterns Review", "Software Engineering", "CIS 493", "CSU Student Center", At(1, 16), 2, 6,
            "Class, sequence and state diagrams plus the Observer, Strategy and Factory patterns. Bring your project diagrams.", michael, emma);
        S(sarah, "SQL Joins & Normalization Practice", "Database Systems", "CIS 430", "University Library", At(2, 14), 2, 5,
            "Practice problems on joins, subqueries and 1NF-3NF. Laptops with PostgreSQL recommended.", alex);
        // Full session (3/3) that Alex is NOT in -> demonstrates the capacity rule.
        S(michael, "Trees & Graph Traversal Drill", "Data Structures", "CIS 265", "Engineering Building", At(3, 18), 1.5, 3,
            "BST operations, BFS/DFS and Dijkstra on the whiteboard. Small group on purpose.", sarah, emma);
        // Available (only organizer).
        S(emma, "TCP/IP & Subnetting Workshop", "Computer Networks", "CIS 368", "Campus Study Room", At(4, 15), 2, 8,
            "Subnetting by hand, the TCP handshake and packet tracing exercises.");
        S(michael, "Pipelining & Cache Memory", "Computer Architecture", "EEC 381", "Engineering Building", At(5, 10), 1.5, 4,
            "Hazards, forwarding and cache mapping problems from the homework set.", emma);
        S(sarah, "Integration Techniques Problem Set", "Calculus", "MTH 182", "University Library", At(6, 13), 2, 6,
            "Integration by parts, partial fractions and trig substitution. We will split the problem set.", emma);
        S(emma, "Functional Programming Concepts", "Programming Languages", "CIS 424", "Online Study Session", At(8, 19), 1.5, 10,
            "Higher-order functions, recursion and type systems. A meeting link is shared in class.", michael, alex);
        // Completed sessions (history).
        S(alex, "Scheduling & Deadlocks Q&A", "Operating Systems", "CIS 345", "Online Study Session", At(-3, 17), 1.5, 6,
            "CPU scheduling algorithms and deadlock detection practice.", sarah, michael);
        S(emma, "ER Diagrams Workshop", "Database Systems", "CIS 430", "Campus Study Room", At(-7, 11), 2, 5,
            "Turning requirements into ER diagrams and relational schemas.", sarah, alex);
        // Cancelled session.
        var cancelled = S(sarah, "Sprint Planning Practice", "Software Engineering", "CIS 493", "Campus Study Room", At(2, 10), 1, 6,
            "Mock sprint planning for the group project.", michael);
        cancelled.Status = SessionStatus.Cancelled;
    }

    /// <summary>
    /// Upcoming sessions with plenty of free seats, organized by Michael and Emma, that Alex, Sarah and any newly
    /// registered student can join during a demo. Idempotent per session (organizer + title), so it can also be
    /// applied to an existing demo database with "db seed" without resetting it.
    /// </summary>
    private async Task<int> SeedJoinableSessionsAsync(string michael, string emma, CancellationToken ct)
    {
        var definitions = new (string Organizer, string Title, string Subject, string Code, string Location, int Day, int Hour, double Hours, int Cap, string Description, string[] Others)[]
        {
            (michael, "Software Testing Practice Lab", "Software Engineering", "CIS 493", "Engineering Building", 1, 18, 2, 10,
                "Write unit tests together: equivalence classes, boundary values and test doubles. Bring a laptop.", []),
            (emma, "SQL Query Clinic", "Database Systems", "CIS 430", "University Library", 2, 17, 1.5, 8,
                "Bring the queries you are stuck on. GROUP BY, HAVING, joins and subqueries.", [michael]),
            (michael, "Linked Lists & Stacks Warm-up", "Data Structures", "CIS 265", "CSU Student Center", 3, 15, 1.5, 6,
                "Gentle review of linked lists, stacks and queues with whiteboard exercises.", []),
            (emma, "Calculus Exam Prep: Series", "Calculus", "MTH 182", "Campus Study Room", 4, 16, 2, 12,
                "Convergence tests, power series and Taylor polynomials. Practice problems provided.", []),
            (michael, "Processes & Threads Review", "Operating Systems", "CIS 345", "Online Study Session", 5, 19, 1.5, 15,
                "Process states, context switching, threads and synchronization with mutexes and semaphores.", [emma]),
            (emma, "Routing & Switching Q&A", "Computer Networks", "CIS 368", "Engineering Building", 6, 14, 1.5, 8,
                "Distance-vector vs. link-state routing, VLANs and switching tables.", []),
            (michael, "Assembly Language Basics", "Computer Architecture", "EEC 381", "University Library", 7, 13, 2, 6,
                "MIPS instructions, registers and simple programs step by step.", []),
            (emma, "Python vs. Java: Language Concepts", "Programming Languages", "CIS 424", "CSU Student Center", 9, 17, 1.5, 10,
                "Compare typing, memory management and scoping rules across languages.", [michael])
        };

        var existing = await db.StudySessions.AsNoTracking()
            .Where(s => s.OrganizerId == michael || s.OrganizerId == emma)
            .Select(s => new { s.OrganizerId, s.Title })
            .ToListAsync(ct);

        var added = 0;
        foreach (var d in definitions)
        {
            if (existing.Any(e => e.OrganizerId == d.Organizer && e.Title == d.Title)) continue;
            var start = At(d.Day, d.Hour);
            var s = new StudySession
            {
                OrganizerId = d.Organizer, Title = d.Title, Subject = d.Subject, CourseCode = d.Code, Location = d.Location,
                StartTimeUtc = start, EndTimeUtc = start.AddHours(d.Hours), MaxParticipants = d.Cap,
                Description = d.Description, CreatedAtUtc = _nowUtc.AddDays(-2)
            };
            s.Participants.Add(new SessionParticipant { UserId = d.Organizer, JoinedAtUtc = s.CreatedAtUtc });
            foreach (var o in d.Others) s.Participants.Add(new SessionParticipant { UserId = o, JoinedAtUtc = _nowUtc.AddDays(-1) });
            db.StudySessions.Add(s);
            added++;
        }
        return added;
    }

    private void SeedTasks(string alex, string sarah, string michael, string emma)
    {
        void T(string user, string title, string course, DateTime due, TaskPriority priority, bool completed = false, string? description = null)
        {
            db.AcademicTasks.Add(new AcademicTask
            {
                UserId = user, Title = title, Course = course, DueDateUtc = due, Priority = priority,
                IsCompleted = completed, CompletedAtUtc = completed ? (due < _nowUtc ? due.AddHours(-6) : _nowUtc.AddHours(-2)) : null,
                Description = description, CreatedAtUtc = _nowUtc.AddDays(-8)
            });
        }

        T(alex, "Complete Database Systems homework", "Database Systems", FromNow(20), TaskPriority.High, description: "Homework 5: normalization and SQL queries (questions 1-8).");
        T(alex, "Prepare for Software Engineering final", "Software Engineering", At(12, 9), TaskPriority.High, description: "Review lecture slides 1-14 and the sample exam.");
        T(alex, "Review Data Structures chapters", "Data Structures", At(-1, 21), TaskPriority.Medium, description: "Chapters 7-9: trees, heaps and graphs.");
        T(alex, "Submit programming assignment", "Programming Languages", At(-2, 23, 59), TaskPriority.High, completed: true);
        T(alex, "Prepare group project presentation", "Software Engineering", At(4, 12), TaskPriority.Medium, description: "Slides for the Nextudy demo: architecture, database design and testing.");
        T(alex, "Study for Operating Systems exam", "Operating Systems", At(6, 18), TaskPriority.Medium);
        T(alex, "Read Computer Networks chapter 3", "Computer Networks", At(-4, 20), TaskPriority.Low, completed: true);

        T(sarah, "Complete Database Systems homework", "Database Systems", At(2, 23, 59), TaskPriority.High);
        T(sarah, "Study for Operating Systems exam", "Operating Systems", At(5, 18), TaskPriority.High);
        T(sarah, "Review Data Structures chapters", "Data Structures", At(-2, 20), TaskPriority.Medium);
        T(sarah, "Submit programming assignment", "Programming Languages", At(-1, 23, 59), TaskPriority.High, completed: true);
        T(sarah, "Prepare group project presentation", "Software Engineering", At(4, 12), TaskPriority.Medium);

        T(michael, "Prepare for Software Engineering final", "Software Engineering", At(12, 9), TaskPriority.High);
        T(michael, "Submit programming assignment", "Programming Languages", At(1, 23, 59), TaskPriority.High);
        T(michael, "Review Data Structures chapters", "Data Structures", At(-3, 20), TaskPriority.Low, completed: true);

        T(emma, "Complete Calculus problem set", "Calculus", At(3, 23, 59), TaskPriority.Medium);
        T(emma, "Study for Computer Networks quiz", "Computer Networks", At(-1, 9), TaskPriority.High);
        T(emma, "Prepare group project presentation", "Software Engineering", At(4, 12), TaskPriority.Medium, completed: true);
    }

    private void SeedEvents(IReadOnlyList<string> userIds)
    {
        foreach (var user in userIds)
        {
            void E(string title, CalendarEventType type, string? course, DateTime start, double? hours, string? location, string? description = null) =>
                db.CalendarEvents.Add(new CalendarEvent
                {
                    UserId = user, Title = title, EventType = type, Course = course, StartTimeUtc = start,
                    EndTimeUtc = hours is null ? null : start.AddHours(hours.Value), Location = location,
                    Description = description, CreatedAtUtc = _nowUtc.AddDays(-9)
                });

            E("Database Systems Midterm", CalendarEventType.Exam, "Database Systems", At(2, 13), 1.25, "Fenn Hall 302", "Covers ER modelling, relational algebra and SQL.");
            E("Software Engineering Final Exam", CalendarEventType.Exam, "Software Engineering", At(12, 10), 2, "Washkewicz Hall 112", "Cumulative final.");
            E("Operating Systems Exam", CalendarEventType.Exam, "Operating Systems", At(7, 14), 1.5, "Fenn Hall 210");
            E("Programming Assignment 4 due", CalendarEventType.Assignment, "Programming Languages", At(1, 23, 59), null, null, "Submit on the course website before midnight.");
            E("Computer Networks Lab Report due", CalendarEventType.Assignment, "Computer Networks", At(5, 23, 59), null, null);
            E("Group project final report due", CalendarEventType.Assignment, "Software Engineering", At(10, 17), null, null);
            E("Software Engineering Lecture", CalendarEventType.Class, "Software Engineering", At(1, 9, 30), 1.25, "Washkewicz Hall 112");
            E("Meet academic advisor", CalendarEventType.Personal, null, At(3, 11), 0.5, "Student Success Center");
            E("Calculus Exam 2", CalendarEventType.Exam, "Calculus", At(-5, 10), 1.25, "Rhodes Tower 1101");
        }
    }

    private async Task SeedActivityNotificationsAsync(string alex, string sarah, CancellationToken ct)
    {
        var uml = await db.StudySessions.FirstAsync(s => s.Title == "UML & Design Patterns Review", ct);
        var sql = await db.StudySessions.FirstAsync(s => s.Title == "SQL Joins & Normalization Practice", ct);
        db.Notifications.AddRange(
            new Notification
            {
                UserId = alex, Type = NotificationType.SessionJoined, Title = "New participant",
                Message = $"Emma Davis joined \"{uml.Title}\".", Link = $"/StudySessions/Details/{uml.Id}",
                DedupKey = "demo-seed:alex-joined", CreatedAtUtc = _nowUtc.AddHours(-26), IsRead = true, ReadAtUtc = _nowUtc.AddHours(-20)
            },
            new Notification
            {
                UserId = sarah, Type = NotificationType.SessionJoined, Title = "New participant",
                Message = $"Alex Morgan joined \"{sql.Title}\".", Link = $"/StudySessions/Details/{sql.Id}",
                DedupKey = "demo-seed:sarah-joined", CreatedAtUtc = _nowUtc.AddHours(-30)
            });
    }

    private async Task SetMetadataAsync(string key, string value, CancellationToken ct)
    {
        var row = await db.AppMetadata.FindAsync([key], ct);
        if (row is null) db.AppMetadata.Add(new AppMetadata { Key = key, Value = value, UpdatedAtUtc = _nowUtc });
        else { row.Value = value; row.UpdatedAtUtc = _nowUtc; }
    }
}
