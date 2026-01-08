namespace PL.Middleware;

using BLL.Infrastructure; 
using System.Text.Json;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context); // Try to run the controller
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex); // If it crashes, handle it here
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        // Default to 500 Internal Server Error
        int statusCode = StatusCodes.Status500InternalServerError;
        var response = new { error = "An internal error occurred." };

        // If it's OUR custom validation error, change to 400 Bad Request
        if (exception is ValidationException valEx)
        {
            statusCode = StatusCodes.Status400BadRequest;
            response = new { error = valEx.Message };
        }

        context.Response.StatusCode = statusCode;

        // Return the error as JSON
        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}