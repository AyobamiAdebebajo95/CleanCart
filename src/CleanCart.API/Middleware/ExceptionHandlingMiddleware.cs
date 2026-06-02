using System.Net;
using System.Text.Json;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace CleanCart.API.Middleware;

/// <summary>
/// Global exception handler. Converts all exceptions to structured JSON error responses
/// with full details and logs them to the console for easy debugging during development.
/// </summary>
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
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var requestPath = context.Request.Path;
        var method = context.Request.Method;
        var traceId = context.TraceIdentifier;

        // Determine status code and user-facing message based on exception type
        var (statusCode, title, errors) = exception switch
        {
            ValidationException ve => (
                HttpStatusCode.BadRequest,
                "One or more validation errors occurred.",
                ve.Errors.Select(e => new ErrorDetail(e.PropertyName, e.ErrorMessage)).ToArray()),

            KeyNotFoundException => (
                HttpStatusCode.NotFound,
                exception.Message,
                Array.Empty<ErrorDetail>()),

            InvalidOperationException => (
                HttpStatusCode.BadRequest,
                exception.Message,
                Array.Empty<ErrorDetail>()),

            UnauthorizedAccessException => (
                HttpStatusCode.Unauthorized,
                exception.Message,
                Array.Empty<ErrorDetail>()),

            DbUpdateConcurrencyException => (
                HttpStatusCode.Conflict,
                "A concurrency conflict occurred. The resource may have been modified by another request.",
                Array.Empty<ErrorDetail>()),

            DbUpdateException dbEx => (
                HttpStatusCode.BadRequest,
                $"Database error: {dbEx.InnerException?.Message ?? dbEx.Message}",
                Array.Empty<ErrorDetail>()),

            ArgumentException => (
                HttpStatusCode.BadRequest,
                exception.Message,
                Array.Empty<ErrorDetail>()),

            NotImplementedException => (
                HttpStatusCode.NotImplemented,
                "This feature is not yet implemented.",
                Array.Empty<ErrorDetail>()),

            TimeoutException => (
                HttpStatusCode.RequestTimeout,
                "The request timed out. Please try again.",
                Array.Empty<ErrorDetail>()),

            _ => (
                HttpStatusCode.InternalServerError,
                "An unexpected error occurred.",
                Array.Empty<ErrorDetail>())
        };

        // Log with full details — always visible in console during development
        var logLevel = statusCode switch
        {
            HttpStatusCode.InternalServerError => LogLevel.Error,
            HttpStatusCode.Conflict => LogLevel.Warning,
            HttpStatusCode.BadRequest => LogLevel.Warning,
            _ => LogLevel.Information
        };

        _logger.Log(logLevel,
            exception,
            "[{Method} {Path}] {StatusCode} {Title} | TraceId: {TraceId}",
            method, requestPath, (int)statusCode, title, traceId);

        // Build the response
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var response = new ErrorResponse
        {
            Status = (int)statusCode,
            Title = title,
            TraceId = traceId,
            Path = $"{method} {requestPath}",
            Timestamp = DateTime.UtcNow,
            Errors = errors.Length > 0 ? errors : null,
            // Include full exception details in Development for easy debugging
            ExceptionType = _env.IsDevelopment() ? exception.GetType().FullName : null,
            Detail = _env.IsDevelopment() ? exception.Message : null,
            StackTrace = _env.IsDevelopment() ? exception.StackTrace : null,
            InnerException = _env.IsDevelopment() && exception.InnerException is not null
                ? exception.InnerException.Message
                : null
        };

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
    }
}

/// <summary>Structured error response returned to the client.</summary>
internal class ErrorResponse
{
    public int Status { get; init; }
    public string Title { get; init; } = string.Empty;
    public string TraceId { get; init; } = string.Empty;
    public string Path { get; init; } = string.Empty;
    public DateTime Timestamp { get; init; }
    public ErrorDetail[]? Errors { get; init; }
    public string? ExceptionType { get; init; }
    public string? Detail { get; init; }
    public string? StackTrace { get; init; }
    public string? InnerException { get; init; }
}

/// <summary>Individual validation or field-level error.</summary>
internal record ErrorDetail(string Field, string Message);
