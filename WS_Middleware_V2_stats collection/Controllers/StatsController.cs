using Microsoft.AspNetCore.Mvc;
using WS_Middleware_V2_stats_collection.Models;

namespace WS_Middleware_V2_stats_collection.Controllers;

public class StatsController : Controller
{
    //DI
    private readonly Stats stats;

    public StatsController(Stats stats)
    {
        this.stats = stats;
    }
    
    [HttpGet]
    public IActionResult Index()
    {
        return View(stats);
    }
}