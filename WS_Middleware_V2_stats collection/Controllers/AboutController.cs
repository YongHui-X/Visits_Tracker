using Microsoft.AspNetCore.Mvc;

namespace WS_Middleware_V2_stats_collection.Controllers;

public class AboutController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}