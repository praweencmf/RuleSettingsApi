using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace RuleSettings.Tests;

[Collection("API host")]
public class SpcRuleValidationTests
{
    [Fact]
    public async Task HttpValidationEnforcesLegacyFrequencyCriteriaAndCheckTypes()
    {
        var service = new StubService();
        using var factory = new WebApplicationFactory<AuthController>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?> { ["Jwt:Secret"] = new string('x', 32) }));
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<ISpcRuleService>();
                services.AddSingleton<ISpcRuleService>(service);
                services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = "Test";
                    options.DefaultChallengeScheme = "Test";
                }).AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>("Test", _ => { });
            });
        });
        using var client = factory.CreateClient();

        static JsonObject Valid() => new()
        {
            ["name"] = "Test", ["checkType"] = "SPC_GROUP", ["facility"] = "Facility",
            ["prodLevel"] = "Level", ["checkFreq"] = 0, ["criteria"] = "AND",
            ["products"] = new JsonArray("Product")
        };

        var invalid = new List<JsonObject>();
        var missingFrequency = Valid(); missingFrequency.Remove("checkFreq"); invalid.Add(missingFrequency);
        var negativeFrequency = Valid(); negativeFrequency["checkFreq"] = -1; invalid.Add(negativeFrequency);
        var longFrequency = Valid(); longFrequency["checkFreq"] = 100; invalid.Add(longFrequency);
        var missingCriteria = Valid(); missingCriteria.Remove("criteria"); invalid.Add(missingCriteria);
        var invalidCriteria = Valid(); invalidCriteria["criteria"] = "XOR"; invalid.Add(invalidCriteria);
        var countLot = Valid(); countLot["checkType"] = "COUNT_LOT"; invalid.Add(countLot);
        var countDay = Valid(); countDay["checkType"] = "COUNT_DAY"; invalid.Add(countDay);
        foreach (var request in invalid)
        {
            using var response = await client.PostAsJsonAsync("/api/spc-rules", request);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
        Assert.Equal(0, service.SaveCalls);

        var upperBound = Valid(); upperBound["checkFreq"] = 99; upperBound["criteria"] = "OR";
        foreach (var request in new[] { Valid(), upperBound })
        {
            using var response = await client.PostAsJsonAsync("/api/spc-rules", request);
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }
        Assert.Equal(2, service.SaveCalls);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task ServiceRejectsMissingProducts(bool reference, bool emptySeries)
    {
        var service = new SpcRuleService(null!, null!, null!, null!, null!, null!, null!, null!, null!);
        var request = new SpcRuleRequest
        {
            CheckType = reference ? RuleTypeNames.SpcReference : RuleTypeNames.SpcGroup,
            CheckFreq = 1,
            Product = reference ? "Reference" : null,
            SeriesProducts = emptySeries ? new List<string> { "" } : new List<string>()
        };
        await Assert.ThrowsAsync<ValidationException>(() => service.CreateAsync(request));
    }

    private sealed class StubService : ISpcRuleService
    {
        public int SaveCalls { get; private set; }
        public Task<SpcRuleResponse> CreateAsync(SpcRuleRequest request)
        {
            SaveCalls++;
            return Task.FromResult(new SpcRuleResponse());
        }
        public Task<SpcRuleResponse> UpdateAsync(int id, SpcRuleRequest request) => throw new NotSupportedException();
        public Task<List<SpcRuleResponse>> GetAllAsync() => throw new NotSupportedException();
        public Task<FacilityProdLevelResponse> GetFacilitiesAsync() => throw new NotSupportedException();
        public Task<List<ProductResponse>> GetProductsAsync(string facility, string prodLevel, int masterId) => throw new NotSupportedException();
        public Task DeleteAsync(int id) => throw new NotSupportedException();
    }

    private sealed class TestAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public TestAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
            : base(options, logger, encoder) { }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var identity = new ClaimsIdentity(new[] { new Claim(ClaimNames.Menu, MenuKeys.SpcRuleSettings) }, Scheme.Name);
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name)));
        }
    }
}
