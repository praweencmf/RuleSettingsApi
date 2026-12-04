using System.Diagnostics;
using ClassLibrary1;

namespace RuleSettings.Api.Middleware;

public sealed class RequestLoggingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var started = Stopwatch.GetTimestamp();
        try
        {
            await next(context);
        }
        finally
        {
            var status = context.Response.StatusCode;
            var route = (context.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText;
            var userId = context.User.Identity?.IsAuthenticated == true ? context.User.Identity.Name : null;
            var message = FormattableString.Invariant(
                $"HTTP {context.Request.Method} {route ?? "(no route)"} responded {status} in {Stopwatch.GetElapsedTime(started).TotalMilliseconds:F1} ms (traceId {context.TraceIdentifier}, userId {userId ?? "null"})");
            if (status >= 500)
                LogMgr.Trace(LogTraceNames.Error, LogTraceType.Error, message);
            else
                LogMgr.Trace(LogTraceNames.Info, LogTraceType.Information, message);
        }
    }
}
