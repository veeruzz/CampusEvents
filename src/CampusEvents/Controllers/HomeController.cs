using CampusEvents.Models;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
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
            logger.LogError("Unexpected request failure {FaultType}; reference {TraceId}", error.GetType().Name, reference);
        return View(new ErrorViewModel { RequestId = reference });
    }
}
