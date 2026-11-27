using Microsoft.AspNetCore.Mvc;
using System.Net;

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
            ex = RuleSettings.Infrastructure.Data.DbErrors.Translate(ex);
            var (status, title, detail) = Map(ex);
            if (status == HttpStatusCode.InternalServerError)
            {
                _logger.LogError(ex, "Unhandled exception for {Method} {Path} (traceId {TraceId})",
                    context.Request.Method, context.Request.Path, context.TraceIdentifier);
            }
            else
            {
                _logger.LogWarning("{Title}: {Detail}", title, detail);
            }

            var problem = new ProblemDetails { Status = (int)status, Title = title, Detail = detail, Instance = context.Request.Path };
            problem.Extensions["traceId"] = context.TraceIdentifier;

            context.Response.Clear();
            context.Response.StatusCode = (int)status;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(problem, (System.Text.Json.JsonSerializerOptions?)null, "application/problem+json");
        }
    }

    private static (HttpStatusCode Status, string Title, string Detail) Map(Exception ex) => ex switch
    {
        NotFoundException => (HttpStatusCode.NotFound, "Not Found", ex.Message),
        DuplicateException => (HttpStatusCode.Conflict, "Duplicate", ex.Message),
        ChildRecordsFoundException => (HttpStatusCode.Conflict, "Child Records Found", ex.Message),
        UnauthorizedException => (HttpStatusCode.Unauthorized, "Unauthorized", ex.Message),
        System.ComponentModel.DataAnnotations.ValidationException => (HttpStatusCode.BadRequest, "Validation Failed", ex.Message),
        DatabaseException => (HttpStatusCode.InternalServerError, "Database Error", ex.Message),
        _ => (HttpStatusCode.InternalServerError, "Server Error", "An unexpected error occurred.")
    };
}
