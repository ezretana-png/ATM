using System.Net;
using System.Text.Json;
using ATM.Application.Exceptions;
using ATM.Domain.Exceptions;

namespace ATM.Api.Middleware;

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
            _logger.LogError(ex, "Un error ocurrió: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var statusCode = exception switch
        {
            NotFoundException => (int)HttpStatusCode.NotFound, // 404
            InsufficientFundsException => (int)HttpStatusCode.Conflict, // 409
            DomainException => (int)HttpStatusCode.BadRequest, // 400
            _ => (int)HttpStatusCode.InternalServerError // 500
        };

        context.Response.StatusCode = statusCode;

        // Formato estándar RFC 7807 (ProblemDetails)
        var response = new
        {
            Status = statusCode,
            Title = "Ocurrió un error en la operación",
            Detail = exception.Message
        };

        return context.Response.WriteAsync(
            JsonSerializer.Serialize(response, JsonSerializerOptions.Web)
        );
    }
}
