using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace RuleSettings.Tests;

public class ExceptionHandlingMiddlewareTests
{
    [Theory]
    [InlineData(typeof(NotFoundException), HttpStatusCode.NotFound)]
    [InlineData(typeof(DuplicateException), HttpStatusCode.Conflict)]
    [InlineData(typeof(ChildRecordsFoundException), HttpStatusCode.Conflict)]
    [InlineData(typeof(InvalidOperationException), HttpStatusCode.InternalServerError)]
    public async Task Exception_IsMappedToProblemDetails(Type exceptionType, HttpStatusCode expected)
    {
        var middleware = new ExceptionHandlingMiddleware(
            _ => throw (Exception)Activator.CreateInstance(exceptionType, "boom")!, NullLogger<ExceptionHandlingMiddleware>.Instance);
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context);

        context.Response.Body.Position = 0;
        using var json = await JsonDocument.ParseAsync(context.Response.Body);
        Assert.Equal((int)expected, context.Response.StatusCode);
        Assert.Equal((int)expected, json.RootElement.GetProperty("status").GetInt32());
        Assert.StartsWith("application/problem+json", context.Response.ContentType);
    }

}
