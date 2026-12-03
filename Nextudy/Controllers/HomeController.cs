using System.Diagnostics;
using System.Net.Sockets;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Nextudy.Models;
using Npgsql;

namespace Nextudy.Controllers;

public class HomeController(ILogger<HomeController> logger) : Controller
{
    public IActionResult Index() => View();
    public IActionResult About() => View();
    public IActionResult HowItWorks() => View();
    public IActionResult Rules() => View();
    public IActionResult Privacy() => View();
    public IActionResult Contact() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [IgnoreAntiforgeryToken]
    public IActionResult Error()
    {
        var exception = HttpContext.Features.Get<IExceptionHandlerPathFeature>()?.Error;
        var model = new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier };

        if (exception is not null && IsDatabaseUnavailable(exception))
        {
            logger.LogError(exception, "Database unavailable");
            Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            model.StatusCode = 503;
            model.Title = "Database unavailable";
            model.Message = "Nextudy could not connect to its local PostgreSQL database. Start it with ./start-local.sh (or docker compose up -d) and refresh this page.";
        }
        else
        {
            Response.StatusCode = StatusCodes.Status500InternalServerError;
        }
        return View("Error", model);
    }

    [Route("Home/StatusCode/{code:int}")]
    [IgnoreAntiforgeryToken]
    public IActionResult StatusCodePage(int code)
    {
        var model = new ErrorViewModel { StatusCode = code, RequestId = HttpContext.TraceIdentifier };
        (model.Title, model.Message) = code switch
        {
            400 => ("Bad request", "The request could not be processed. If you submitted a form, reload the page and try again."),
            403 => ("Access denied", "You don't have permission to do that. Only the owner or organizer can change this record."),
            404 => ("Page not found", "The page or record you are looking for does not exist or was removed."),
            _ => ("Something went wrong", "The request could not be completed.")
        };
        return View("Error", model);
    }

    private static bool IsDatabaseUnavailable(Exception ex)
    {
        for (var e = ex; e is not null; e = e.InnerException)
        {
            if (e is SocketException || e is NpgsqlException { IsTransient: true }) return true;
            if (e is NpgsqlException npg && npg.InnerException is SocketException or TimeoutException) return true;
            if (e is PostgresException { SqlState: "3D000" or "28P01" or "57P03" }) return true; // db missing, bad password, starting up
        }
        return false;
    }
}
