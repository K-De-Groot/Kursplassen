using Microsoft.AspNetCore.Diagnostics;
using Kursplassen.Api.Exceptions;

namespace Kursplassen.Api.Middleware;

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
        int statusCode = exception switch
        {
            CourseNotFoundException => StatusCodes.Status404NotFound,
            CourseForbiddenException => StatusCodes.Status403Forbidden,
            CourseCapacityException => StatusCodes.Status409Conflict,
            RegistrationNotFoundException => StatusCodes.Status404NotFound,
            RegistrationConflictException => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError, 
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "An unexpected error occurred.");
        }
        else
        {
            _logger.LogWarning(exception, "A request failed: {Message}", exception.Message);
        }
        
        httpContext.Response.StatusCode = statusCode;
        
        string message = statusCode == StatusCodes.Status500InternalServerError
            ? "An unexpected error occurred."
            : exception.Message;

        await httpContext.Response.WriteAsJsonAsync(
            new
            {
                status = statusCode,
                message
            },
            cancellationToken);

        return true;
    }
}