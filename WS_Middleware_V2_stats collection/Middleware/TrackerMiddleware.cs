using WS_Middleware_V2_stats_collection.Models;

namespace WS_Middleware_V2_stats_collection.Middleware;

public class TrackerMiddleware
{
    private readonly Stats stats;
    
    //points to next middleware
    private RequestDelegate next; 
    
    //consturctor with DI in brackets, stats
    public TrackerMiddleware(RequestDelegate next, Stats stats)
    {
        this.next = next;
        this.stats = stats;
    }

    public async Task Invoke(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLower(); //value treats it like a string
        
        if (path == "/home" || path == "/")
        {
            stats.HomeVisits++;
        } else if (path == "/about")
        {
            stats.AboutVisits++;
        }
        await next(context);
    }
}