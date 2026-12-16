using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http.Json;
using System.Reflection;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Module = RuleSettings.Domain.Entities.Module;

namespace RuleSettings.Tests;

[Collection("API host")]
public class MenuItemModuleValidationTests
{
    /// <summary>Missing and deleted modules fail before either write. Author: Praween Kumar.</summary>
    [Theory]
    [InlineData(2147483647)]
    [InlineData(2)]
    public async Task MissingOrDeletedModulesAreRejected(int moduleId)
    {
        var fixture = new Fixture();
        var request = Request(moduleId);
        var create = await Assert.ThrowsAsync<ValidationException>(() => fixture.Service.CreateAsync(request));
        var update = await Assert.ThrowsAsync<ValidationException>(() => fixture.Service.UpdateAsync(10, request));
        Assert.Equal($"Module '{moduleId}' was not found or is deleted.", create.Message);
        Assert.Equal(create.Message, update.Message);
        Assert.Equal(0, fixture.Writes);
    }

    /// <summary>Active modules permit create and update with the expected audit identity. Author: Praween Kumar.</summary>
    [Fact]
    public async Task ActiveModuleAllowsBothWrites()
    {
        var fixture = new Fixture();
        await fixture.Service.CreateAsync(Request(1));
        await fixture.Service.UpdateAsync(10, Request(1));
        Assert.Equal(2, fixture.Writes);
        Assert.Equal(1, fixture.Created!.ModuleId);
        Assert.Equal("test-user", fixture.Created.CreateBy);
        Assert.Equal(10, fixture.Updated!.Id);
        Assert.Equal(1, fixture.Updated.ModuleId);
        Assert.Equal("test-user", fixture.Updated.UpdateBy);
    }

    /// <summary>Missing menu item takes precedence over module validation on update. Author: Praween Kumar.</summary>
    [Fact]
    public async Task MissingMenuItemReturnsNotFoundWithoutWrite()
    {
        var fixture = new Fixture();
        await Assert.ThrowsAsync<NotFoundException>(() => fixture.Service.UpdateAsync(999, Request(2147483647)));
        Assert.Equal(0, fixture.Writes);
    }

    /// <summary>HTTP POST and PUT expose safe errors and preserve valid writes. Author: Praween Kumar.</summary>
    [Fact]
    public async Task HttpRoutesValidateModuleAndMissingMenu()
    {
        var fixture = new Fixture();
        using var factory = new WebApplicationFactory<AuthController>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?> { ["Jwt:Secret"] = new string('x', 32) }));
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IMenuItemService>();
                services.AddSingleton<IMenuItemService>(fixture.Service);
                services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = "MenuTest";
                    options.DefaultChallengeScheme = "MenuTest";
                }).AddScheme<AuthenticationSchemeOptions, MenuTestAuthenticationHandler>("MenuTest", _ => { });
            });
        });
        using var client = factory.CreateClient();
        foreach (var id in new[] { 2147483647, 2 })
        {
            using var post = await client.PostAsJsonAsync("/api/menu-items", Request(id));
            using var put = await client.PutAsJsonAsync("/api/menu-items/10", Request(id));
            Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, put.StatusCode);
            using var problem = JsonDocument.Parse(await put.Content.ReadAsStringAsync());
            Assert.Equal($"Module '{id}' was not found or is deleted.", problem.RootElement.GetProperty("detail").GetString());
        }
        using var missing = await client.PutAsJsonAsync("/api/menu-items/999", Request(1));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(0, fixture.Writes);
        using var validPost = await client.PostAsJsonAsync("/api/menu-items", Request(1));
        using var validPut = await client.PutAsJsonAsync("/api/menu-items/10", Request(1));
        Assert.Equal(HttpStatusCode.Created, validPost.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, validPut.StatusCode);
        Assert.Equal(2, fixture.Writes);
    }

    /// <summary>Only the precise Oracle foreign key and error number are treated as the module race. Author: Praween Kumar.</summary>
    [Theory]
    [InlineData(2291, "ORA-02291: integrity constraint (RTT_ADMIN.FK_SMI_MODULES_ID) violated - parent key not found", true)]
    [InlineData(2291, "ORA-02291: integrity constraint (RTT_ADMIN.OTHER_FK) violated - parent key not found", false)]
    [InlineData(2292, "ORA-02292: integrity constraint (RTT_ADMIN.FK_SMI_MODULES_ID) violated", false)]
    [InlineData(2291, "ORA-02291: integrity constraint (OTHER.FK_SMI_MODULES_ID) violated", false)]
    public void ForeignKeyRaceIsClassifiedPrecisely(int number, string message, bool expected) =>
        Assert.Equal(expected, DbErrors.IsMenuModuleForeignKey(number, message));

    /// <summary>Client validation is explicit while unclassified database errors do not disclose Oracle details. Author: Praween Kumar.</summary>
    [Theory]
    [InlineData(true, HttpStatusCode.BadRequest)]
    [InlineData(false, HttpStatusCode.InternalServerError)]
    public async Task ProblemDetailsAreSafe(bool validation, HttpStatusCode expected)
    {
        Exception exception = validation
            ? new ValidationException("Module '2147483647' was not found or is deleted.")
            : new DatabaseException("ORA-02291: secret constraint details", 2291);
        var middleware = new ExceptionHandlingMiddleware(_ => throw exception, NullLogger<ExceptionHandlingMiddleware>.Instance);
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        await middleware.InvokeAsync(context);
        context.Response.Body.Position = 0;
        using var json = await JsonDocument.ParseAsync(context.Response.Body);
        Assert.Equal((int)expected, context.Response.StatusCode);
        var detail = json.RootElement.GetProperty("detail").GetString();
        Assert.Equal(validation ? exception.Message : "A database error occurred.", detail);
        Assert.DoesNotContain("ORA-", detail);
    }

    /// <summary>Builds a valid menu item request for a selected module. Author: Praween Kumar.</summary>
    private static MenuItemRequest Request(int moduleId) =>
        new() { Name = "test", SequenceNumber = 1, PageUrl = "test.aspx", ModuleId = moduleId };

    private sealed class Fixture : ICurrentUser
    {
        public int Writes { get; private set; }
        public MenuItem? Created { get; private set; }
        public MenuItem? Updated { get; private set; }
        public string UserId => "test-user";
        public IReadOnlyCollection<string> Groups => [];
        public IReadOnlyCollection<string> Roles => [];
        public IReadOnlyCollection<string> MenuKeys => [];
        public MenuItemService Service { get; }

        /// <summary>Provides isolated repositories and a real request mapper. Author: Praween Kumar.</summary>
        public Fixture()
        {
            var menuItems = Proxy<IMenuItemRepository>((method, args) => method.Name switch
            {
                nameof(IMenuItemRepository.GetByIdAsync) => Task.FromResult<MenuItem?>(
                    (int)args![0]! == 10 ? new MenuItem { Id = 10 } : null),
                nameof(IMenuItemRepository.GetByNameAsync) => Task.FromResult(new List<MenuItem>()),
                nameof(IMenuItemRepository.AddAsync) => Save((MenuItem)args![0]!, true),
                nameof(IMenuItemRepository.UpdateAsync) => Save((MenuItem)args![0]!, false),
                _ => throw new NotSupportedException(method.Name)
            });
            var modules = Proxy<IModuleRepository>((method, args) => method.Name switch
            {
                nameof(IModuleRepository.GetByIdAsync) => Task.FromResult<Module?>((int)args![0]! switch
                {
                    1 => new Module { Id = 1 },
                    2 => new Module { Id = 2, DeleteBy = "deleted" },
                    _ => null
                }),
                _ => throw new NotSupportedException(method.Name)
            });
            var mapper = new MapperConfiguration(cfg => cfg.AddProfile<MenuItemsProfile>(), NullLoggerFactory.Instance).CreateMapper();
            Service = new MenuItemService(menuItems, modules, null!, mapper, this);
        }

        /// <summary>Captures fake persistence calls. Author: Praween Kumar.</summary>
        private Task Save(MenuItem item, bool create)
        {
            Writes++;
            if (create) Created = item;
            else Updated = item;
            return Task.CompletedTask;
        }
    }

    /// <summary>Creates a focused repository fake. Author: Praween Kumar.</summary>
    private static T Proxy<T>(Func<MethodInfo, object?[]?, object?> handler) where T : class
    {
        var instance = DispatchProxy.Create<T, AssignmentValidationTests.RepositoryProxy<T>>();
        ((AssignmentValidationTests.RepositoryProxy<T>)(object)instance).Handler = handler;
        return instance;
    }

    private sealed class MenuTestAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        /// <summary>Configures test-only menu authentication. Author: Praween Kumar.</summary>
        public MenuTestAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
            : base(options, logger, encoder) { }

        /// <summary>Grants the menu-item policy to the test client. Author: Praween Kumar.</summary>
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var identity = new ClaimsIdentity([new Claim(ClaimNames.Menu, MenuKeys.MenuItems)], Scheme.Name);
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name)));
        }
    }
}
