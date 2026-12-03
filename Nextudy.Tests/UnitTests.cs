using System.ComponentModel.DataAnnotations;
using Nextudy.Infrastructure;
using Nextudy.Models;
using Nextudy.Services;
using Nextudy.ViewModels;

namespace Nextudy.Tests;

/// <summary>Pure business-rule tests (no database).</summary>
public class UnitTests
{
    private static readonly DateTime Now = new(2026, 12, 2, 15, 0, 0, DateTimeKind.Utc);

    private static StudySession Session(int startOffsetHours, int max = 4, SessionStatus status = SessionStatus.Scheduled) => new()
    {
        Title = "t", Subject = "s", Location = "l", OrganizerId = "o", MaxParticipants = max, Status = status,
        StartTimeUtc = Now.AddHours(startOffsetHours), EndTimeUtc = Now.AddHours(startOffsetHours + 2)
    };

    [Theory]
    [InlineData(5, 1, SessionStatus.Scheduled, SessionDisplayStatus.Open)]
    [InlineData(5, 4, SessionStatus.Scheduled, SessionDisplayStatus.Full)]
    [InlineData(-1, 1, SessionStatus.Scheduled, SessionDisplayStatus.InProgress)]
    [InlineData(-5, 1, SessionStatus.Scheduled, SessionDisplayStatus.Completed)]
    [InlineData(5, 1, SessionStatus.Cancelled, SessionDisplayStatus.Cancelled)]
    [InlineData(-5, 4, SessionStatus.Cancelled, SessionDisplayStatus.Cancelled)]
    public void Session_display_status_is_derived_from_time_capacity_and_state(int startOffset, int count, SessionStatus stored, SessionDisplayStatus expected)
    {
        Assert.Equal(expected, StudySessionService.GetDisplayStatus(Session(startOffset, 4, stored), count, Now));
    }

    [Fact]
    public void Joining_closes_when_the_session_starts()
    {
        Assert.True(StudySessionService.IsJoiningOpen(Session(1), Now));
        Assert.False(StudySessionService.IsJoiningOpen(Session(0), Now));
        Assert.False(StudySessionService.IsJoiningOpen(Session(1, status: SessionStatus.Cancelled), Now));
    }

    [Theory]
    [InlineData(false, 3, AcademicTaskStatus.Pending)]
    [InlineData(false, -3, AcademicTaskStatus.Overdue)]
    [InlineData(true, -3, AcademicTaskStatus.Completed)]
    [InlineData(true, 3, AcademicTaskStatus.Completed)]
    public void Task_status_depends_on_completion_and_deadline(bool completed, int dueOffsetHours, AcademicTaskStatus expected)
    {
        var task = new AcademicTask { IsCompleted = completed, DueDateUtc = Now.AddHours(dueOffsetHours) };
        Assert.Equal(expected, task.GetStatus(Now));
    }

    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void Session_form_rejects_end_before_start_and_bad_capacity()
    {
        var model = new StudySessionFormViewModel
        {
            Title = "Review", Subject = "Calculus", Location = "Library",
            StartTime = new DateTime(2030, 1, 1, 16, 0, 0), EndTime = new DateTime(2030, 1, 1, 15, 0, 0), MaxParticipants = 1
        };
        var errors = Validate(model);
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(model.MaxParticipants)));
        Assert.Contains(errors, e => e.ErrorMessage == "End time must be later than the start time.");
    }

    [Fact]
    public void Session_form_requires_fields()
    {
        var errors = Validate(new StudySessionFormViewModel { StartTime = null, EndTime = null, MaxParticipants = null });
        foreach (var field in new[] { "Title", "Subject", "Location", "StartTime", "EndTime", "MaxParticipants" })
            Assert.Contains(errors, e => e.MemberNames.Contains(field));
    }

    [Fact]
    public void Register_form_requires_matching_passwords()
    {
        var errors = Validate(new RegisterViewModel { FullName = "A B", Email = "a@b.edu", Password = "Password1", ConfirmPassword = "Password2" });
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(RegisterViewModel.ConfirmPassword)));
    }

    [Fact]
    public void Local_time_round_trips_through_utc()
    {
        var local = new DateTime(2026, 7, 4, 16, 30, 0);
        Assert.Equal(local, LocalTime.ToLocal(LocalTime.ToUtc(local)));
        Assert.Equal(DateTimeKind.Utc, LocalTime.ToUtc(local).Kind);
    }
}
