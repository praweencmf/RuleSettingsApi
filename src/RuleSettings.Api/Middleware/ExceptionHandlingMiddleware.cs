using Microsoft.AspNetCore.Mvc;
using System.Net;
using ClassLibrary1;

namespace RuleSettings.Api.Middleware;

// Single place that turns exceptions into RFC 7807 ProblemDetails responses.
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
            ex = DbErrors.Translate(ex);
            var (status, title, detail) = Map(ex);
            var logMessage = $"Request failed with {ex.GetType().Name} (traceId {context.TraceIdentifier})";
            if (status == HttpStatusCode.InternalServerError)
            {
                LogMgr.Trace(LogTraceNames.Error, LogTraceType.Error, logMessage);
                _logger.LogError("Request failed with {ExceptionType} (traceId {TraceId})",
                    ex.GetType().Name, context.TraceIdentifier);
            }
            else
            {
                LogMgr.Trace(LogTraceNames.Info, LogTraceType.Information, logMessage);
                _logger.LogWarning("Request failed with {ExceptionType} (traceId {TraceId})",
                    ex.GetType().Name, context.TraceIdentifier);
            }

            var problem = new ProblemDetails { Status = (int)status, Title = title, Detail = detail, Instance = context.Request.Path };
            problem.Extensions["traceId"] = context.TraceIdentifier;

            context.Response.Clear();
            context.Response.StatusCode = (int)status;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(problem, (System.Text.Json.JsonSerializerOptions?)null, "application/problem+json");
        }
    }

    /// <summary>Maps errors to safe HTTP problem details. Author: Praween Kumar.</summary>
    private static (HttpStatusCode Status, string Title, string Detail) Map(Exception ex) => ex switch
    {
        NotFoundException => (HttpStatusCode.NotFound, "Not Found", ex.Message),
        DuplicateException => (HttpStatusCode.Conflict, "Duplicate", ex.Message),
        ChildRecordsFoundException => (HttpStatusCode.Conflict, "Child Records Found", ex.Message),
        UnauthorizedException => (HttpStatusCode.Unauthorized, "Unauthorized", ex.Message),
        System.ComponentModel.DataAnnotations.ValidationException => (HttpStatusCode.BadRequest, "Validation Failed", ex.Message),
        DatabaseException => (HttpStatusCode.InternalServerError, "Database Error", "A database error occurred."),
        _ => (HttpStatusCode.InternalServerError, "Server Error", "An unexpected error occurred.")
    };
}
