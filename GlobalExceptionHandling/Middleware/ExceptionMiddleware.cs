using System.Text.Json;
using GlobalExceptionHandling.Models;

namespace GlobalExceptionHandling.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Unhandled Exception Occurred");

            await HandleException(context, ex);
        }
    }

    private static async Task HandleException(
        HttpContext context,
        Exception ex)
    {
        context.Response.ContentType = "application/json";

        int statusCode = StatusCodes.Status500InternalServerError;

        if (ex is ArgumentException)
            statusCode = StatusCodes.Status400BadRequest;

        var response = new ErrorResponse
        {
            StatusCode = statusCode,
            Message = ex.Message,
            Details = ex.InnerException?.Message
        };

        context.Response.StatusCode = statusCode;

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response));
    }
}