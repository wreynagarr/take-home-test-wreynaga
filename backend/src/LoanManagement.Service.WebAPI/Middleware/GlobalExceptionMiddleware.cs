using System.Diagnostics;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagement.Service.WebAPI.Middleware;

/// <summary>
/// Translates unhandled exceptions into RFC 7807 problem responses
/// (application/problem+json) and logs them with structured properties.
/// Every response carries a traceId so a client error can be correlated with the logs.
/// </summary>
public sealed class GlobalExceptionMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            var errors = ex.Errors
                .Select(e => new { field = e.PropertyName, message = e.ErrorMessage })
                .ToArray();

            logger.LogWarning(
                "Validation failed for {Method} {Path}. Errors: {@ValidationErrors}",
                context.Request.Method, context.Request.Path, errors);

            await WriteProblem(context, HttpStatusCode.BadRequest,
                "Validation failed", "One or more validation errors occurred.",
                extensions: new Dictionary<string, object?> { ["errors"] = errors });
        }
        catch (UnauthorizedAccessException ex)
        {
            logger.LogWarning("Unauthorized request to {Path}: {Reason}",
                context.Request.Path, ex.Message);

            await WriteProblem(context, HttpStatusCode.Unauthorized,
                "Unauthorized", ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            logger.LogWarning("Resource not found for {Path}: {Reason}",
                context.Request.Path, ex.Message);

            await WriteProblem(context, HttpStatusCode.NotFound, "Not found", ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning("Business rule violation for {Path}: {Reason}",
                context.Request.Path, ex.Message);

            await WriteProblem(context, HttpStatusCode.UnprocessableEntity,
                "Business rule violation", ex.Message);
        }
        catch (Exception ex)
        {
            var traceId = Activity.Current?.Id ?? context.TraceIdentifier;

            logger.LogError(ex,
                "Unhandled exception for {Method} {Path}. TraceId: {TraceId}",
                context.Request.Method, context.Request.Path, traceId);

            await WriteProblem(context, HttpStatusCode.InternalServerError,
                "Internal server error",
                "An unexpected error occurred. Please try again later.");
        }
    }

    private static Task WriteProblem(
        HttpContext context,
        HttpStatusCode status,
        string title,
        string detail,
        Dictionary<string, object?>? extensions = null)
    {
        var problem = new ProblemDetails
        {
            Status = (int)status,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        problem.Extensions["traceId"] = Activity.Current?.Id ?? context.TraceIdentifier;

        if (extensions is not null)
            foreach (var (key, value) in extensions)
                problem.Extensions[key] = value;

        context.Response.StatusCode = (int)status;
        context.Response.ContentType = "application/problem+json";
        return context.Response.WriteAsync(JsonSerializer.Serialize(problem, JsonOptions));
    }
}
