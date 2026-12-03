using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Nextudy.Data;

/// <summary>Migration, seeding and the guarded demo reset used by the setup/reset scripts.</summary>
public class DatabaseMaintenance(
    ApplicationDbContext db,
    DemoDataSeeder seeder,
    DemoMode demo,
    IHostEnvironment env,
    ILogger<DatabaseMaintenance> logger)
{
    private static readonly HashSet<string> LoopbackHosts = new(StringComparer.OrdinalIgnoreCase) { "localhost", "127.0.0.1", "::1", "[::1]" };

    public async Task MigrateAsync(CancellationToken ct = default)
    {
        var pending = (await db.Database.GetPendingMigrationsAsync(ct)).ToList();
        if (pending.Count > 0) logger.LogInformation("Applying {Count} migration(s): {Names}", pending.Count, string.Join(", ", pending));
        await db.Database.MigrateAsync(ct);
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (!demo.IsActive) throw new InvalidOperationException("Demo seeding is only available in the LocalDemo environment with Demo:Enabled=true.");
        if (string.IsNullOrWhiteSpace(demo.Options.Password)) throw new InvalidOperationException("Demo:Password is not configured.");
        await seeder.SeedAsync(demo.Options.Password, ct);
    }

    /// <summary>Returns null when the connected database is verified to be the dedicated local demo database, otherwise the reason it is not.</summary>
    public async Task<string?> VerifyDemoDatabaseAsync(CancellationToken ct = default)
    {
        var configProblem = VerifyDemoConfiguration();
        if (configProblem is not null) return configProblem;

        var actual = await db.Database.SqlQuery<string>($"SELECT current_database() AS \"Value\"").SingleAsync(ct);
        if (!string.Equals(actual, demo.Options.ExpectedDatabaseName, StringComparison.Ordinal))
            return $"Connected database '{actual}' is not '{demo.Options.ExpectedDatabaseName}'.";

        // The database must either carry the marker written by the demo seeder or contain no user accounts yet.
        var hasMarker = await db.AppMetadata.AnyAsync(m => m.Key == "environment" && m.Value == DemoOptions.EnvironmentName, ct);
        if (!hasMarker && await db.Users.AnyAsync(ct))
            return "Database contains user accounts but no LocalDemo marker; refusing to treat it as the demo database.";
        return null;
    }

    /// <summary>Checks that need no database access: environment, demo switch, loopback host and database name.</summary>
    public string? VerifyDemoConfiguration()
    {
        if (!env.IsEnvironment(DemoOptions.EnvironmentName)) return $"Environment is '{env.EnvironmentName}', not '{DemoOptions.EnvironmentName}'.";
        if (!demo.IsActive) return "Demo mode is disabled (Demo:Enabled=false).";

        var csb = new NpgsqlConnectionStringBuilder(db.Database.GetConnectionString());
        var hosts = (csb.Host ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (hosts.Length == 0 || hosts.Any(h => !LoopbackHosts.Contains(h)))
            return $"Database host '{csb.Host}' is not a local loopback address.";
        if (!string.Equals(csb.Database, demo.Options.ExpectedDatabaseName, StringComparison.Ordinal))
            return $"Configured database '{csb.Database}' is not the dedicated demo database '{demo.Options.ExpectedDatabaseName}'.";
        return null;
    }

    public async Task ResetDemoAsync(CancellationToken ct = default)
    {
        // Refuse before touching the database at all when the configuration is not the local demo one.
        var configProblem = VerifyDemoConfiguration();
        if (configProblem is not null) throw new InvalidOperationException("Reset refused: " + configProblem);
        await MigrateAsync(ct);
        var problem = await VerifyDemoDatabaseAsync(ct);
        if (problem is not null) throw new InvalidOperationException("Reset refused: " + problem);

        var tables = db.Model.GetEntityTypes()
            .Select(t => t.GetTableName())
            .Where(n => !string.IsNullOrEmpty(n))
            .Distinct()
            .Select(n => $"\"{n!.Replace("\"", "\"\"")}\"")
            .ToList();

        // Table names come from the EF model, not from user input.
#pragma warning disable EF1002
        await db.Database.ExecuteSqlRawAsync($"TRUNCATE TABLE {string.Join(", ", tables)} RESTART IDENTITY CASCADE", ct);
#pragma warning restore EF1002
        db.ChangeTracker.Clear();
        logger.LogWarning("Demo database '{Database}' was cleared", demo.Options.ExpectedDatabaseName);

        await SeedAsync(ct);
    }
}
