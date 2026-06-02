using responsemodel.Dtos.Response;
using responsemodel.Exceptions;
using System.Net;
using System.Text.Json;

namespace responsemodel.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = exception switch
        {
            NotFoundException ex => new ExceptionResponse(
                HttpStatusCode.NotFound,
                ex.Message
            ),
            responsemodel.Exceptions.ValidationException ex => new ExceptionResponse(
                HttpStatusCode.BadRequest,
                ex.Message
            ),
            UnauthorizedAccessException ex => new ExceptionResponse(
                HttpStatusCode.Unauthorized,
                ex.Message
            ),
            _ => new ExceptionResponse(
                HttpStatusCode.InternalServerError,
                "An unexpected error occurred"
            )
        };

        context.Response.StatusCode = (int)response.StatusCode;

        var result = JsonSerializer.Serialize(
            ApiResponse<object>.Fail(response.Message),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }
        );

        await context.Response.WriteAsync(result);
    }
}

public record ExceptionResponse(HttpStatusCode StatusCode, string Message);