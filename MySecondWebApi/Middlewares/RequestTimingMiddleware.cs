namespace MySecondWebApi.Middlewares;

using System.Diagnostics;

//Register this middleware as the first in pipeline to get accurate time of request processing 
public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _logger;

    //Constructor accepts the next delegate in the pipeling
    public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    //InvokeAsync method to process the context
    public async Task InvokeAsync(HttpContext context)
    {
        //middleware logic 
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation("Incoming request : {Method} {Path}",
        context.Request.Method,
        context.Request.Path);

        //pass control down the pipelin
        await _next(context);

        //stop the stop watch and log the time taken to finish the request
        stopwatch.Stop();
        _logger.LogInformation("Completed in {ElapsedMs}ms with status {StatusCode}",
        stopwatch.ElapsedMilliseconds,
        context.Response.StatusCode);
    }
}
