namespace Nextudy.Data;

/// <summary>Bound from the "Demo" configuration section. Only honoured when the environment is LocalDemo.</summary>
public class DemoOptions
{
    public const string SectionName = "Demo";
    public const string EnvironmentName = "LocalDemo";

    /// <summary>Master switch for demo-only features (demo accounts panel, quick sign-in, seeding, reset).</summary>
    public bool Enabled { get; set; }

    /// <summary>Create demo records automatically when the app starts.</summary>
    public bool SeedOnStartup { get; set; }

    /// <summary>Password used for all fictional demo accounts.</summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>The only database name the reset command is allowed to touch.</summary>
    public string ExpectedDatabaseName { get; set; } = "nextudy_local";

    public static readonly IReadOnlyList<DemoAccount> Accounts =
    [
        new("Alex Morgan", "alex@nextudy.demo", "Computer Science"),
        new("Sarah Wilson", "sarah@nextudy.demo", "Computer Engineering"),
        new("Michael Chen", "michael@nextudy.demo", "Information Systems"),
        new("Emma Davis", "emma@nextudy.demo", "Mathematics")
    ];
}

public record DemoAccount(string FullName, string Email, string Major);

/// <summary>Resolved once at startup: true only when environment == LocalDemo AND Demo:Enabled == true.</summary>
public class DemoMode(bool isActive, DemoOptions options)
{
    public bool IsActive { get; } = isActive;
    public DemoOptions Options { get; } = options;
}
