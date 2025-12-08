using System.Net;
using System.Text.Json;

namespace RestaurantReservation.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception has occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        var response = context.Response;

        var isTestEnv = _env.IsEnvironment("Test");
        var errorResponse = new
        {
            error = (isTestEnv || _env.IsDevelopment()) ? exception.Message : "An internal server error occurred",
            stackTrace = (isTestEnv || _env.IsDevelopment()) ? exception.StackTrace : null
        };

        switch (exception)
        {
            case ArgumentException:
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                break;
            case InvalidOperationException:
                response.StatusCode = (int)HttpStatusCode.Conflict;
                break;
            case UnauthorizedAccessException:
                response.StatusCode = (int)HttpStatusCode.Unauthorized;
                break;
            case Domain.Exceptions.NotFoundException:
                response.StatusCode = (int)HttpStatusCode.NotFound;
                break;
            case Domain.Exceptions.ValidationException:
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                break;
            case Domain.Exceptions.ConflictException:
                response.StatusCode = (int)HttpStatusCode.Conflict;
                break;
            case Domain.Exceptions.ForbiddenException:
                response.StatusCode = (int)HttpStatusCode.Forbidden;
                break;
            case Domain.Exceptions.UnauthorizedException:
                response.StatusCode = (int)HttpStatusCode.Unauthorized;
                break;
            default:
                response.StatusCode = (int)HttpStatusCode.InternalServerError;
                // errorResponse already set above for test/dev/prod
                break;
        }

        var result = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(result);
    }
}