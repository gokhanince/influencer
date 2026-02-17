using System.Net;
using System.Text.Json;
using InfluencerAdvertiserPlatform.Models;

namespace InfluencerAdvertiserPlatform.Middleware;

/// <summary>
/// Global error handling middleware for consistent error responses
/// </summary>
public class GlobalErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalErrorHandlingMiddleware> _logger;

    public GlobalErrorHandlingMiddleware(RequestDelegate next, ILogger<GlobalErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var statusCode = HttpStatusCode.InternalServerError;
        var message = "An unexpected error occurred";

        switch (exception)
        {
            case ArgumentNullException argNullEx:
                statusCode = HttpStatusCode.BadRequest;
                message = $"Required argument is missing: {argNullEx.ParamName}";
                break;

            case ArgumentException argEx:
                statusCode = HttpStatusCode.BadRequest;
                message = $"Invalid argument: {argEx.Message}";
                break;

            case InvalidOperationException invOpEx:
                statusCode = HttpStatusCode.BadRequest;
                message = $"Invalid operation: {invOpEx.Message}";
                break;

            case UnauthorizedAccessException unAuthEx:
                statusCode = HttpStatusCode.Unauthorized;
                message = "Unauthorized access";
                break;

            case KeyNotFoundException keyNotFoundEx:
                statusCode = HttpStatusCode.NotFound;
                message = $"Resource not found: {keyNotFoundEx.Message}";
                break;

            case TimeoutException timeoutEx:
                statusCode = HttpStatusCode.RequestTimeout;
                message = "Request timeout";
                break;
        }

        context.Response.StatusCode = (int)statusCode;
        var response = new ApiResponse(false, message, (int)statusCode);

        return context.Response.WriteAsJsonAsync(response);
    }
}

/// <summary>
/// Extension methods for error handling middleware
/// </summary>
public static class ErrorHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalErrorHandling(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<GlobalErrorHandlingMiddleware>();
    }
}
