using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Nextudy.Data;
using Npgsql;

namespace Nextudy.Tests;

/// <summary>
/// Runs the app against the ISOLATED test database (default "nextudy_test"), never the demo database.
/// The connection comes from NEXTUDY_TEST_CONNECTION, or is built from the repository's .env file.
/// The database is dropped and re-created once per test run; the fixture refuses any name not ending in "_test".
/// </summary>
public class NextudyFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public string ConnectionString { get; } = ResolveConnectionString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:DefaultConnection", ConnectionString);
    }

    public async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();
    }

    Task IAsyncLifetime.DisposeAsync() => Task.CompletedTask;

    private static string ResolveConnectionString()
    {
        var cs = Environment.GetEnvironmentVariable("NEXTUDY_TEST_CONNECTION");
        if (string.IsNullOrWhiteSpace(cs))
        {
            var env = ReadDotEnv();
            string Get(string k, string d) => env.TryGetValue(k, out var v) && v.Length > 0 ? v : d;
            if (!env.ContainsKey("NEXTUDY_DB_PASSWORD"))
                throw new InvalidOperationException("Set NEXTUDY_TEST_CONNECTION or run ./setup-local.sh to create .env before running integration tests.");
            cs = $"Host={Get("NEXTUDY_DB_HOST", "localhost")};Port={Get("NEXTUDY_DB_PORT", "5433")};Database={Get("NEXTUDY_TEST_DB_NAME", "nextudy_test")};" +
                 $"Username={Get("NEXTUDY_DB_USER", "nextudy_demo")};Password={env["NEXTUDY_DB_PASSWORD"]}";
        }

        var database = new NpgsqlConnectionStringBuilder(cs).Database ?? "";
        if (!database.EndsWith("_test", StringComparison.Ordinal))
            throw new InvalidOperationException($"Refusing to run destructive tests against '{database}'. The test database name must end with '_test'.");
        return cs;
    }

    private static Dictionary<string, string> ReadDotEnv()
    {
        var result = new Dictionary<string, string>();
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var path = Path.Combine(dir.FullName, ".env");
            if (!File.Exists(path)) continue;
            foreach (var line in File.ReadAllLines(path))
            {
                var t = line.Trim();
                if (t.Length == 0 || t.StartsWith('#') || !t.Contains('=')) continue;
                var i = t.IndexOf('=');
                result[t[..i].Trim()] = t[(i + 1)..].Trim().Trim('"');
            }
            break;
        }
        return result;
    }
}

[CollectionDefinition(Name)]
public class DatabaseCollection : ICollectionFixture<NextudyFactory>
{
    public const string Name = "database";
}
