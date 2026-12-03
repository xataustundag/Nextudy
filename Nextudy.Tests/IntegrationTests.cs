using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Nextudy.Data;
using Nextudy.Models;
using Nextudy.Services;

namespace Nextudy.Tests;

[Collection(DatabaseCollection.Name)]
public partial class IntegrationTests(NextudyFactory factory)
{
    private const string Password = "Passw0rd!";

    // ---------- helpers ----------
    private async Task<ApplicationUser> NewUserAsync(string name = "Test Student")
    {
        using var scope = factory.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var email = $"u{Guid.NewGuid():N}@test.edu";
        var user = new ApplicationUser { UserName = email, Email = email, FullName = name };
        var result = await users.CreateAsync(user, Password);
        Assert.True(result.Succeeded, string.Join(";", result.Errors.Select(e => e.Description)));
        return user;
    }

    private async Task<StudySession> NewSessionAsync(string organizerId, int max = 4, int startInHours = 24, SessionStatus status = SessionStatus.Scheduled)
    {
        using var scope = factory.Services.CreateScope();
        var svc = scope.ServiceProvider.GetRequiredService<StudySessionService>();
        var s = await svc.CreateAsync(new StudySession
        {
            OrganizerId = organizerId, Title = "Integration session", Subject = "Software Engineering", Location = "Library",
            StartTimeUtc = DateTime.UtcNow.AddHours(startInHours), EndTimeUtc = DateTime.UtcNow.AddHours(startInHours + 2), MaxParticipants = max
        });
        if (status != SessionStatus.Scheduled)
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await db.StudySessions.Where(x => x.Id == s.Id).ExecuteUpdateAsync(u => u.SetProperty(x => x.Status, status));
        }
        return s;
    }

    private async Task<JoinResult> JoinAsync(int sessionId, string userId)
    {
        using var scope = factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<StudySessionService>().JoinAsync(sessionId, userId);
    }

    private async Task<int> ParticipantCountAsync(int sessionId)
    {
        using var scope = factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().SessionParticipants.CountAsync(p => p.StudySessionId == sessionId);
    }

    private HttpClient Client() => factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = true });

    [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"")]
    private static partial Regex TokenRegex();

    private static async Task<string> TokenAsync(HttpClient client, string url)
    {
        var html = await client.GetStringAsync(url);
        return TokenRegex().Match(html).Groups[1].Value;
    }

    private static async Task<HttpResponseMessage> PostAsync(HttpClient client, string pageWithForm, string url, Dictionary<string, string> form)
    {
        form["__RequestVerificationToken"] = await TokenAsync(client, pageWithForm);
        return await client.PostAsync(url, new FormUrlEncodedContent(form));
    }

    private async Task<HttpClient> SignedInClientAsync(ApplicationUser user)
    {
        var client = Client();
        var r = await PostAsync(client, "/Account/Login", "/Account/Login", new() { ["Email"] = user.Email!, ["Password"] = Password });
        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
        Assert.Equal("/Dashboard", r.Headers.Location?.OriginalString);
        return client;
    }

    // ---------- study session rules ----------
    [Fact]
    public async Task Organizer_is_first_participant_and_join_updates_count()
    {
        var org = await NewUserAsync();
        var s = await NewSessionAsync(org.Id);
        Assert.Equal(1, await ParticipantCountAsync(s.Id));
        Assert.Equal(JoinResult.Joined, await JoinAsync(s.Id, (await NewUserAsync()).Id));
        Assert.Equal(2, await ParticipantCountAsync(s.Id));
    }

    [Fact]
    public async Task Cannot_join_twice()
    {
        var s = await NewSessionAsync((await NewUserAsync()).Id);
        var u = await NewUserAsync();
        Assert.Equal(JoinResult.Joined, await JoinAsync(s.Id, u.Id));
        Assert.Equal(JoinResult.AlreadyJoined, await JoinAsync(s.Id, u.Id));
        Assert.Equal(2, await ParticipantCountAsync(s.Id));
    }

    [Fact]
    public async Task Cannot_join_full_cancelled_started_or_missing_sessions()
    {
        var full = await NewSessionAsync((await NewUserAsync()).Id, max: 2);
        Assert.Equal(JoinResult.Joined, await JoinAsync(full.Id, (await NewUserAsync()).Id));
        Assert.Equal(JoinResult.Full, await JoinAsync(full.Id, (await NewUserAsync()).Id));

        var cancelled = await NewSessionAsync((await NewUserAsync()).Id, status: SessionStatus.Cancelled);
        Assert.Equal(JoinResult.Cancelled, await JoinAsync(cancelled.Id, (await NewUserAsync()).Id));

        var started = await NewSessionAsync((await NewUserAsync()).Id, startInHours: -1);
        Assert.Equal(JoinResult.JoiningClosed, await JoinAsync(started.Id, (await NewUserAsync()).Id));

        var finished = await NewSessionAsync((await NewUserAsync()).Id, startInHours: -5);
        Assert.Equal(JoinResult.Completed, await JoinAsync(finished.Id, (await NewUserAsync()).Id));

        Assert.Equal(JoinResult.NotFound, await JoinAsync(int.MaxValue, (await NewUserAsync()).Id));
    }

    [Fact]
    public async Task Concurrent_joins_never_exceed_capacity()
    {
        var s = await NewSessionAsync((await NewUserAsync()).Id, max: 3); // organizer + 2 open spots
        var users = new List<ApplicationUser>();
        for (var i = 0; i < 12; i++) users.Add(await NewUserAsync());

        var results = await Task.WhenAll(users.Select(u => Task.Run(() => JoinAsync(s.Id, u.Id))));

        Assert.Equal(2, results.Count(r => r == JoinResult.Joined));
        Assert.Equal(10, results.Count(r => r == JoinResult.Full));
        Assert.Equal(3, await ParticipantCountAsync(s.Id));
    }

    [Fact]
    public async Task Concurrent_duplicate_joins_by_same_user_insert_once()
    {
        var s = await NewSessionAsync((await NewUserAsync()).Id, max: 10);
        var u = await NewUserAsync();
        var results = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Task.Run(() => JoinAsync(s.Id, u.Id))));
        Assert.Equal(1, results.Count(r => r == JoinResult.Joined));
        Assert.Equal(2, await ParticipantCountAsync(s.Id));
    }

    [Fact]
    public async Task Duplicate_participation_is_blocked_by_database_constraint()
    {
        var s = await NewSessionAsync((await NewUserAsync()).Id);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db.SessionParticipants.Add(new SessionParticipant { StudySessionId = s.Id, UserId = s.OrganizerId });
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Leave_rules()
    {
        var org = await NewUserAsync();
        var s = await NewSessionAsync(org.Id);
        var u = await NewUserAsync();
        using var scope = factory.Services.CreateScope();
        var svc = scope.ServiceProvider.GetRequiredService<StudySessionService>();
        Assert.Equal(LeaveResult.NotJoined, await svc.LeaveAsync(s.Id, u.Id));
        await JoinAsync(s.Id, u.Id);
        Assert.Equal(LeaveResult.Left, await svc.LeaveAsync(s.Id, u.Id));
        Assert.Equal(LeaveResult.OrganizerCannotLeave, await svc.LeaveAsync(s.Id, org.Id));
        Assert.Equal(1, await ParticipantCountAsync(s.Id));
    }

    [Fact]
    public async Task Joining_notifies_organizer_and_reminder_sync_does_not_duplicate()
    {
        var org = await NewUserAsync();
        var s = await NewSessionAsync(org.Id, startInHours: 3); // inside the 24h reminder window
        await JoinAsync(s.Id, (await NewUserAsync()).Id);

        using var scope = factory.Services.CreateScope();
        var notifications = scope.ServiceProvider.GetRequiredService<NotificationService>();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db.AcademicTasks.Add(new AcademicTask { UserId = org.Id, Title = "Late", DueDateUtc = DateTime.UtcNow.AddHours(-2) });
        await db.SaveChangesAsync();

        await notifications.SyncRemindersAsync(org.Id);
        await notifications.SyncRemindersAsync(org.Id);
        await Task.WhenAll(Enumerable.Range(0, 3).Select(async _ =>
        {
            using var s2 = factory.Services.CreateScope();
            await s2.ServiceProvider.GetRequiredService<NotificationService>().SyncRemindersAsync(org.Id);
        }));

        var list = await db.Notifications.Where(n => n.UserId == org.Id).ToListAsync();
        Assert.Single(list, n => n.Type == NotificationType.SessionJoined);
        Assert.Single(list, n => n.Type == NotificationType.SessionReminder);
        Assert.Single(list, n => n.Type == NotificationType.TaskOverdue);
    }

    [Fact]
    public async Task Demo_seeder_is_idempotent_and_hashes_passwords()
    {
        using var scope = factory.Services.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<DemoDataSeeder>();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await seeder.SeedAsync("Demo123!");
        var counts1 = (await db.Users.CountAsync(), await db.StudySessions.CountAsync(), await db.AcademicTasks.CountAsync(), await db.CalendarEvents.CountAsync());
        await seeder.SeedAsync("Demo123!");
        var counts2 = (await db.Users.CountAsync(), await db.StudySessions.CountAsync(), await db.AcademicTasks.CountAsync(), await db.CalendarEvents.CountAsync());
        Assert.Equal(counts1, counts2);

        var alex = await db.Users.SingleAsync(u => u.Email == "alex@nextudy.demo");
        Assert.NotNull(alex.PasswordHash);
        Assert.DoesNotContain("Demo123!", alex.PasswordHash);
        Assert.True(await db.StudySessions.CountAsync(s => s.Organizer!.Email!.EndsWith("@nextudy.demo")) >= 8);
    }

    [Fact]
    public async Task Demo_reset_is_refused_outside_LocalDemo()
    {
        using var scope = factory.Services.CreateScope();
        var maintenance = scope.ServiceProvider.GetRequiredService<DatabaseMaintenance>();
        Assert.NotNull(await maintenance.VerifyDemoDatabaseAsync());
        await Assert.ThrowsAsync<InvalidOperationException>(() => maintenance.ResetDemoAsync());
    }

    // ---------- HTTP: authentication & authorization ----------
    [Fact]
    public async Task Protected_pages_redirect_to_login_when_signed_out()
    {
        var client = Client();
        foreach (var url in new[] { "/Dashboard", "/StudySessions", "/Tasks", "/Calendar", "/Notifications", "/Profile" })
        {
            var r = await client.GetAsync(url);
            Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
            Assert.StartsWith("http://localhost/Account/Login", r.Headers.Location!.ToString());
        }
    }

    [Fact]
    public async Task Register_then_dashboard_works_for_new_user_without_records()
    {
        var client = Client();
        var email = $"new{Guid.NewGuid():N}@test.edu";
        var r = await PostAsync(client, "/Account/Register", "/Account/Register", new()
        {
            ["FullName"] = "New Student", ["Email"] = email, ["Password"] = Password, ["ConfirmPassword"] = Password
        });
        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
        var dashboard = await client.GetAsync("/Dashboard");
        Assert.Equal(HttpStatusCode.OK, dashboard.StatusCode);
        var html = await dashboard.Content.ReadAsStringAsync();
        Assert.Contains("New!", html);
        Assert.Contains("data-testid=\"stat-pending\">0<", html);

        // Duplicate registration is rejected with a friendly message.
        var client2 = Client();
        var dup = await PostAsync(client2, "/Account/Register", "/Account/Register", new()
        {
            ["FullName"] = "Copy Cat", ["Email"] = email, ["Password"] = Password, ["ConfirmPassword"] = Password
        });
        Assert.Equal(HttpStatusCode.OK, dup.StatusCode);
        Assert.Contains("already exists", await dup.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Wrong_password_is_rejected()
    {
        var user = await NewUserAsync();
        var client = Client();
        var r = await PostAsync(client, "/Account/Login", "/Account/Login", new() { ["Email"] = user.Email!, ["Password"] = "Wrong1234" });
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        Assert.Contains("Invalid email or password.", await r.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Posts_without_antiforgery_token_are_rejected()
    {
        var user = await NewUserAsync();
        var client = await SignedInClientAsync(user);
        var r = await client.PostAsync("/Tasks/Create", new FormUrlEncodedContent(new Dictionary<string, string> { ["Title"] = "x", ["DueDate"] = "2030-01-01T10:00" }));
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
    }

    [Fact]
    public async Task Students_cannot_edit_or_cancel_other_organizers_sessions()
    {
        var owner = await NewUserAsync();
        var s = await NewSessionAsync(owner.Id);
        var other = await SignedInClientAsync(await NewUserAsync());

        var edit = await other.GetAsync($"/StudySessions/Edit/{s.Id}");
        Assert.Equal(HttpStatusCode.Redirect, edit.StatusCode);
        Assert.Contains("/Account/AccessDenied", edit.Headers.Location!.ToString());

        var cancel = await PostAsync(other, "/Tasks/Create", $"/StudySessions/Cancel/{s.Id}", new());
        Assert.Contains("/Account/AccessDenied", cancel.Headers.Location!.ToString());
        var delete = await PostAsync(other, "/Tasks/Create", $"/StudySessions/Delete/{s.Id}", new());
        Assert.Contains("/Account/AccessDenied", delete.Headers.Location!.ToString());

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Assert.Equal(SessionStatus.Scheduled, (await db.StudySessions.SingleAsync(x => x.Id == s.Id)).Status);
    }

    [Fact]
    public async Task Students_cannot_see_or_change_other_students_tasks_and_events()
    {
        var owner = await NewUserAsync();
        int taskId, eventId;
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var task = new AcademicTask { UserId = owner.Id, Title = "Secret-task-zq9", DueDateUtc = DateTime.UtcNow.AddDays(1) };
            var ev = new CalendarEvent { UserId = owner.Id, Title = "Secret-exam-zq9", StartTimeUtc = DateTime.UtcNow.AddDays(2) };
            db.AddRange(task, ev);
            await db.SaveChangesAsync();
            (taskId, eventId) = (task.Id, ev.Id);
        }

        var other = await SignedInClientAsync(await NewUserAsync());
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/Tasks/Edit/{taskId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/Calendar/Event/{eventId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await PostAsync(other, "/Tasks/Create", $"/Tasks/Delete/{taskId}", new())).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await PostAsync(other, "/Tasks/Create", $"/Calendar/DeleteEvent/{eventId}", new())).StatusCode);
        Assert.DoesNotContain("Secret-task-zq9", await (await other.GetAsync("/Tasks")).Content.ReadAsStringAsync());

        using var check = factory.Services.CreateScope();
        Assert.True(await check.ServiceProvider.GetRequiredService<ApplicationDbContext>().AcademicTasks.AnyAsync(t => t.Id == taskId));
    }

    [Fact]
    public async Task Task_lifecycle_over_http()
    {
        var client = await SignedInClientAsync(await NewUserAsync());
        var create = await PostAsync(client, "/Tasks/Create", "/Tasks/Create", new()
        {
            ["Title"] = "Write report", ["DueDate"] = DateTime.Now.AddDays(2).ToString("yyyy-MM-ddTHH:mm"), ["Priority"] = "High"
        });
        Assert.Equal(HttpStatusCode.Redirect, create.StatusCode);

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var task = await db.AcademicTasks.AsNoTracking().SingleAsync(t => t.Title == "Write report" && t.CreatedAtUtc > DateTime.UtcNow.AddMinutes(-1));

        await PostAsync(client, "/Tasks", $"/Tasks/SetStatus/{task.Id}", new() { ["completed"] = "true" });
        Assert.True((await db.AcademicTasks.AsNoTracking().SingleAsync(t => t.Id == task.Id)).IsCompleted);
        await PostAsync(client, "/Tasks", $"/Tasks/SetStatus/{task.Id}", new() { ["completed"] = "false" });
        Assert.False((await db.AcademicTasks.AsNoTracking().SingleAsync(t => t.Id == task.Id)).IsCompleted);

        var invalid = await PostAsync(client, "/Tasks/Create", "/Tasks/Create", new() { ["Title"] = "", ["DueDate"] = "not-a-date" });
        Assert.Equal(HttpStatusCode.OK, invalid.StatusCode);
        Assert.Contains("Enter a task title.", await invalid.Content.ReadAsStringAsync());

        await PostAsync(client, "/Tasks", $"/Tasks/Delete/{task.Id}", new());
        Assert.False(await db.AcademicTasks.AnyAsync(t => t.Id == task.Id));
    }

    [Fact]
    public async Task Session_create_validates_and_capacity_cannot_drop_below_participants()
    {
        var orgUser = await NewUserAsync();
        var client = await SignedInClientAsync(orgUser);
        var bad = await PostAsync(client, "/StudySessions/Create", "/StudySessions/Create", new()
        {
            ["Title"] = "Past session", ["Subject"] = "Calculus", ["Location"] = "Library",
            ["StartTime"] = "2020-01-01T10:00", ["EndTime"] = "2020-01-01T09:00", ["MaxParticipants"] = "99"
        });
        var html = await bad.Content.ReadAsStringAsync();
        Assert.Contains("The start time must be in the future.", html);
        Assert.Contains("End time must be later than the start time.", html);
        Assert.Contains("Capacity must be between 2 and 50", html);

        var s = await NewSessionAsync(orgUser.Id, max: 5);
        await JoinAsync(s.Id, (await NewUserAsync()).Id);
        await JoinAsync(s.Id, (await NewUserAsync()).Id);
        var start = DateTime.Now.AddDays(3);
        var shrink = await PostAsync(client, $"/StudySessions/Edit/{s.Id}", $"/StudySessions/Edit/{s.Id}", new()
        {
            ["Title"] = "Integration session", ["Subject"] = "Software Engineering", ["Location"] = "Library",
            ["StartTime"] = start.ToString("yyyy-MM-ddTHH:mm"), ["EndTime"] = start.AddHours(1).ToString("yyyy-MM-ddTHH:mm"), ["MaxParticipants"] = "2"
        });
        Assert.Contains("Capacity cannot be lower than that", await shrink.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Participant_can_withdraw_over_http_and_spot_is_freed()
    {
        var s = await NewSessionAsync((await NewUserAsync()).Id, max: 2);
        var student = await NewUserAsync();
        var client = await SignedInClientAsync(student);

        var join = await PostAsync(client, $"/StudySessions/Details/{s.Id}", $"/StudySessions/Join/{s.Id}", new());
        Assert.Equal(HttpStatusCode.Redirect, join.StatusCode);
        Assert.Equal(2, await ParticipantCountAsync(s.Id));
        Assert.Contains("data-testid=\"withdraw-button\"", await client.GetStringAsync("/StudySessions/Mine"));

        // Withdraw from a card: returns to the page the student was on.
        var leave = await PostAsync(client, "/StudySessions/Mine", $"/StudySessions/Leave/{s.Id}", new() { ["returnUrl"] = "/StudySessions/Mine" });
        Assert.Equal("/StudySessions/Mine", leave.Headers.Location!.OriginalString);
        Assert.Equal(1, await ParticipantCountAsync(s.Id));

        // The freed spot can be taken by someone else, and the student can re-join later.
        Assert.Equal(JoinResult.Joined, await JoinAsync(s.Id, (await NewUserAsync()).Id));
        Assert.Equal(JoinResult.Full, await JoinAsync(s.Id, student.Id));

        // External return URLs are ignored (open-redirect protection).
        var s2 = await NewSessionAsync((await NewUserAsync()).Id);
        await JoinAsync(s2.Id, student.Id);
        var evil = await PostAsync(client, "/StudySessions/Mine", $"/StudySessions/Leave/{s2.Id}", new() { ["returnUrl"] = "https://example.com/" });
        Assert.Equal($"/StudySessions/Details/{s2.Id}", evil.Headers.Location!.OriginalString);
    }

    [Fact]
    public async Task Demo_features_are_disabled_outside_LocalDemo()
    {
        var client = Client();
        var login = await client.GetStringAsync("/Account/Login");
        Assert.DoesNotContain("Demo Accounts", login);
        var r = await PostAsync(client, "/Account/Login", "/Account/DemoLogin", new() { ["email"] = "alex@nextudy.demo" });
        Assert.Equal(HttpStatusCode.NotFound, r.StatusCode);
    }

    [Fact]
    public async Task Pages_do_not_reference_external_resources()
    {
        var anonymous = Client();
        var signedIn = await SignedInClientAsync(await NewUserAsync());
        foreach (var (client, url) in new[] { "/", "/Account/Login", "/Account/Register", "/Home/About" }.Select(u => (anonymous, u))
                     .Concat(new[] { "/Dashboard", "/StudySessions", "/Calendar", "/Tasks", "/Notifications", "/Profile" }.Select(u => (signedIn, u))))
        {
            var html = await client.GetStringAsync(url);
            var external = Regex.Matches(html, "(?:src|href)=\"(https?://[^\"]+)\"").Select(m => m.Groups[1].Value).ToList();
            Assert.True(external.Count == 0, $"{url} references {string.Join(", ", external)}");
        }
    }
}
