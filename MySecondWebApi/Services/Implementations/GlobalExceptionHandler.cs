using Microsoft.AspNetCore.Diagnostics;
using MySecondWebApi.DTOs;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }
    
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        //Log the exception internally
        _logger.LogError(exception, "An unexpected error occured {message}", exception.Message);

        //build response payload using ErrorResponse DTO
        var response = new ErrorResponse(
            Status: StatusCodes.Status500InternalServerError,
            Message: "An unexpected internal server error occurred.",
            TimeStamp: DateTime.UtcNow
        );

        //set the http response status code
        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        //add response to http context
        httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        return true; // 
    }
}