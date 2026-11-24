using System.Net;
using System.Text.Json;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using RuleSettings.Api.Middleware;
using RuleSettings.Application.Exceptions;
using RuleSettings.Application.Mapping;
using RuleSettings.Infrastructure.Security;

namespace RuleSettings.Tests;

public class CryptoTests
{
    [Fact]
    public void EncryptThenDecrypt_ReturnsOriginal()
    {
        var crypto = new CryptoService("dev-key");
        var cipher = crypto.Encrypt("S3cret!");

        Assert.NotEqual("S3cret!", cipher);
        Assert.Equal("S3cret!", crypto.Decrypt(cipher));
    }

    [Fact]
    public void Decrypt_WithWrongKey_Throws()
    {
        var cipher = new CryptoService("key-a").Encrypt("S3cret!");

        Assert.ThrowsAny<Exception>(() => new CryptoService("key-b").Decrypt(cipher));
    }

    [Fact]
    public void MissingKey_Throws() => Assert.Throws<InvalidOperationException>(() => new CryptoService((string?)null));

    [Fact]
    public void ConnectionString_EncPasswordIsDecrypted()
    {
        var crypto = new CryptoService("dev-key");
        var cs = $"User Id=U;Password=ENC:{crypto.Encrypt("pw1")};Data Source=x";

        Assert.Equal("User Id=U;Password=pw1;Data Source=x", ConnectionStringResolver.Resolve(cs, crypto));
    }
}

public class MappingTests
{
    [Fact]
    public void Profiles_AreValid()
    {
        var config = new MapperConfiguration(
            cfg => cfg.AddMaps(typeof(AccessControlProfile).Assembly), Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        config.AssertConfigurationIsValid();
    }
}

public class ExceptionMiddlewareTests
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
