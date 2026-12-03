using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nextudy.Data;
using Nextudy.Models;
using Nextudy.Services;

// Maintenance commands used by the scripts:  dotnet run -- db migrate | db seed | db verify | db reset --confirm
var command = args.Length >= 2 && args[0] == "db" ? args[1] : null;
var confirmed = args.Contains("--confirm");
var hostArgs = command is null ? args : args.Skip(2).Where(a => a != "--confirm").ToArray();

var builder = WebApplication.CreateBuilder(hostArgs);
var env = builder.Environment;

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "ConnectionStrings:DefaultConnection is not configured. Run ./setup-local.sh (or setup-local.ps1), " +
        "or set the ConnectionStrings__DefaultConnection environment variable. See README.md.");
}

builder.Services.AddDbContext<ApplicationDbContext>(o => o.UseNpgsql(connectionString));

var demoOptions = builder.Configuration.GetSection(DemoOptions.SectionName).Get<DemoOptions>() ?? new DemoOptions();
var demoMode = new DemoMode(env.IsEnvironment(DemoOptions.EnvironmentName) && demoOptions.Enabled, demoOptions);
builder.Services.AddSingleton(demoMode);

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(o =>
    {
        o.User.RequireUniqueEmail = true;
        o.SignIn.RequireConfirmedAccount = false; // no e-mail delivery in the local environment
        o.SignIn.RequireConfirmedEmail = false;
        o.Password.RequiredLength = 8;
        o.Password.RequireDigit = true;
        o.Password.RequireLowercase = true;
        o.Password.RequireUppercase = true;
        o.Password.RequireNonAlphanumeric = false;
        o.Lockout.AllowedForNewUsers = true;
        o.Lockout.MaxFailedAccessAttempts = 10;
        o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1);
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/Account/Login";
    o.LogoutPath = "/Account/Logout";
    o.AccessDeniedPath = "/Account/AccessDenied";
    o.Cookie.Name = "Nextudy.Auth";
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.Cookie.SecurePolicy = env.IsProduction() ? CookieSecurePolicy.Always : CookieSecurePolicy.SameAsRequest;
    o.ExpireTimeSpan = TimeSpan.FromHours(8);
    o.SlidingExpiration = true;
});
builder.Services.AddAntiforgery(o => o.Cookie.Name = "Nextudy.Antiforgery");

builder.Services.AddControllersWithViews(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<StudySessionService>();
builder.Services.AddScoped<DemoDataSeeder>();
builder.Services.AddScoped<DatabaseMaintenance>();

var app = builder.Build();

if (command is not null)
{
    return await RunDatabaseCommandAsync(app, command, confirmed);
}

if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup") || demoMode is { IsActive: true, Options.SeedOnStartup: true })
{
    using var scope = app.Services.CreateScope();
    var maintenance = scope.ServiceProvider.GetRequiredService<DatabaseMaintenance>();
    try
    {
        if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup")) await maintenance.MigrateAsync();
        if (demoMode is { IsActive: true, Options.SeedOnStartup: true }) await maintenance.SeedAsync();
    }
    catch (Exception ex)
    {
        app.Logger.LogCritical(ex, "Database initialisation failed. Is PostgreSQL running? Pages that need data will show a friendly error until it is available.");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
}

if (app.Environment.IsProduction())
{
    // HTTPS is only enforced for a real deployment. The local demo runs on plain http://localhost.
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStatusCodePagesWithReExecute("/Home/StatusCode/{0}");

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "same-origin";
    // Everything is served locally; the policy also prevents accidental calls to external CDNs.
    context.Response.Headers["Content-Security-Policy"] =
        "default-src 'self'; img-src 'self' data:; style-src 'self' 'unsafe-inline'; script-src 'self'; font-src 'self'; connect-src 'self'; form-action 'self'; frame-ancestors 'none'";
    await next();
});

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.Logger.LogInformation("Nextudy running in {Environment} environment. Demo mode: {Demo}", app.Environment.EnvironmentName, demoMode.IsActive ? "ON" : "off");
await app.RunAsync();
return 0;

static async Task<int> RunDatabaseCommandAsync(WebApplication app, string command, bool confirmed)
{
    using var scope = app.Services.CreateScope();
    var maintenance = scope.ServiceProvider.GetRequiredService<DatabaseMaintenance>();
    try
    {
        switch (command)
        {
            case "migrate":
                await maintenance.MigrateAsync();
                Console.WriteLine("Database migrations applied.");
                return 0;
            case "seed":
                await maintenance.MigrateAsync();
                await maintenance.SeedAsync();
                Console.WriteLine("Demo data is present (seeding is idempotent).");
                return 0;
            case "verify":
                var problem = maintenance.VerifyDemoConfiguration();
                if (problem is null)
                {
                    await maintenance.MigrateAsync();
                    problem = await maintenance.VerifyDemoDatabaseAsync();
                }
                Console.WriteLine(problem is null ? "OK: target is the dedicated local demo database." : "NOT A DEMO DATABASE: " + problem);
                return problem is null ? 0 : 3;
            case "reset":
                if (!confirmed)
                {
                    Console.Error.WriteLine("Refusing to reset without --confirm.");
                    return 2;
                }
                await maintenance.ResetDemoAsync();
                Console.WriteLine("Demo database was reset and reseeded.");
                return 0;
            default:
                Console.Error.WriteLine($"Unknown database command '{command}'. Use: migrate | seed | verify | reset --confirm");
                return 2;
        }
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"Database command '{command}' failed: {ex.GetBaseException().Message}");
        return 1;
    }
}

public partial class Program;
