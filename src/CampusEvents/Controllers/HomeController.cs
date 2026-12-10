using CampusEvents.Models;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
namespace CampusEvents.Controllers;
public class HomeController(ILogger<HomeController> logger) : Controller
{
    public IActionResult Index() => View();
    public IActionResult Privacy() => View();
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        Response.StatusCode = StatusCodes.Status500InternalServerError;
        var reference = HttpContext.TraceIdentifier;
        if (HttpContext.Features.Get<IExceptionHandlerFeature>() is { Error: var error })
        {
            var cause = error.GetBaseException();
            logger.LogError("Unexpected request failure {FaultType}; reference {TraceId}; cause {CauseType}; SQL number {SqlNumber}",
                error.GetType().Name, reference, cause.GetType().Name, (cause as SqlException)?.Number);
        }
        return View(new ErrorViewModel { RequestId = reference });
    }

    [Route("Home/Status/{code:int}")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Status(int code)
    {
        Response.StatusCode = HttpContext.Features.Get<IStatusCodeReExecuteFeature>() is null ? 404 : code;
        return View(Response.StatusCode);
    }
}
