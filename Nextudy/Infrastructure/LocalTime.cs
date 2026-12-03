namespace Nextudy.Infrastructure;

/// <summary>
/// All timestamps are stored in UTC (PostgreSQL timestamptz). Forms and pages use the machine's local time zone,
/// which is the presenter's time zone for this local-only application.
/// </summary>
public static class LocalTime
{
    public static TimeZoneInfo Zone { get; set; } = TimeZoneInfo.Local;

    public static DateTime ToLocal(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zone);

    /// <summary>Converts a value typed into a datetime-local/date input (local, unspecified kind) into UTC.</summary>
    public static DateTime ToUtc(DateTime local)
    {
        if (local.Kind == DateTimeKind.Utc) return local;
        var unspecified = DateTime.SpecifyKind(local, DateTimeKind.Unspecified);
        if (Zone.IsInvalidTime(unspecified)) unspecified = unspecified.AddHours(1); // skipped DST hour
        return TimeZoneInfo.ConvertTimeToUtc(unspecified, Zone);
    }

    public static DateTime TodayLocal(DateTime nowUtc) => ToLocal(nowUtc).Date;

    /// <summary>"Today, 4:00 PM", "Tomorrow, 9:30 AM" or "Mon, Dec 7 · 4:00 PM".</summary>
    public static string Friendly(DateTime utc, DateTime nowUtc)
    {
        var local = ToLocal(utc);
        var today = TodayLocal(nowUtc);
        var time = local.ToString("h:mm tt");
        if (local.Date == today) return $"Today, {time}";
        if (local.Date == today.AddDays(1)) return $"Tomorrow, {time}";
        if (local.Date == today.AddDays(-1)) return $"Yesterday, {time}";
        return local.Year == today.Year ? local.ToString("ddd, MMM d · h:mm tt") : local.ToString("ddd, MMM d, yyyy · h:mm tt");
    }

    public static string Relative(DateTime utc, DateTime nowUtc)
    {
        var diff = utc - nowUtc;
        var future = diff >= TimeSpan.Zero;
        var span = diff.Duration();
        string text = span.TotalMinutes < 1 ? "less than a minute"
            : span.TotalMinutes < 60 ? $"{(int)span.TotalMinutes} min"
            : span.TotalHours < 24 ? $"{(int)span.TotalHours} h"
            : $"{(int)span.TotalDays} day{((int)span.TotalDays == 1 ? "" : "s")}";
        return future ? $"in {text}" : $"{text} ago";
    }

    /// <summary>Formats a UTC value for an HTML datetime-local input.</summary>
    public static string ForInput(DateTime utc) => ToLocal(utc).ToString("yyyy-MM-ddTHH:mm");
}
