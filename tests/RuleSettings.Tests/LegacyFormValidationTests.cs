using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using RuleSettings.Application.Dtos;
using RuleSettings.Application.Mapping;
using RuleSettings.Domain.Entities;

namespace RuleSettings.Tests;

public class LegacyFormValidationTests
{
    /// <summary>Checks required legacy sequence values and their three-digit range. Author: Praween Kumar.</summary>
    [Theory]
    [InlineData(null, false)]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(999, true)]
    [InlineData(1000, false)]
    public void ModuleAndMenuItemRequireThreeDigitSequence(int? sequence, bool valid)
    {
        var module = new ModuleRequest { Name = "test", SequenceNumber = sequence };
        var menuItem = new MenuItemRequest
        {
            Name = "test", SequenceNumber = sequence, PageUrl = "test.aspx", ModuleId = 1
        };

        Assert.Equal(valid, IsValid(module));
        Assert.Equal(valid, IsValid(menuItem));
    }

    /// <summary>Checks that omitted sequence JSON is not interpreted as zero. Author: Praween Kumar.</summary>
    [Fact]
    public void MissingSequenceIsInvalid()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var module = JsonSerializer.Deserialize<ModuleRequest>("""{"name":"test"}""", options)!;
        var menuItem = JsonSerializer.Deserialize<MenuItemRequest>(
            """{"name":"test","pageUrl":"test.aspx","moduleId":1}""", options)!;

        Assert.False(IsValid(module));
        Assert.False(IsValid(menuItem));
    }

    /// <summary>Checks validated sequence values survive mapping to persistence entities. Author: Praween Kumar.</summary>
    [Theory]
    [InlineData(0)]
    [InlineData(999)]
    public void SequenceIsMappedToEntities(int sequence)
    {
        var mapper = new MapperConfiguration(
            cfg => cfg.AddMaps(typeof(ModulesProfile).Assembly), NullLoggerFactory.Instance).CreateMapper();
        Assert.Equal(sequence, mapper.Map<Module>(new ModuleRequest { SequenceNumber = sequence }).SequenceNumber);
        Assert.Equal(sequence, mapper.Map<MenuItem>(new MenuItemRequest { SequenceNumber = sequence }).SequenceNumber);
    }

    /// <summary>Checks the menu-item URL required by the legacy form. Author: Praween Kumar.</summary>
    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("  ", false)]
    [InlineData("test.aspx", true)]
    public void MenuItemRequiresPageUrl(string? pageUrl, bool valid)
    {
        var request = new MenuItemRequest { Name = "test", SequenceNumber = 0, PageUrl = pageUrl, ModuleId = 1 };
        Assert.Equal(valid, IsValid(request));
    }

    /// <summary>Checks the legacy and database description limit for roles and groups. Author: Praween Kumar.</summary>
    [Theory]
    [InlineData(250, true)]
    [InlineData(251, false)]
    public void DescriptionsFitLegacyColumns(int length, bool valid)
    {
        var description = new string('x', length);
        Assert.Equal(valid, IsValid(new RoleRequest { Name = "test", Description = description }));
        Assert.Equal(valid, IsValid(new UserGroupRoleRequest { Name = "test", Description = description }));
    }

    /// <summary>Runs all annotations on a request object. Author: Praween Kumar.</summary>
    private static bool IsValid(object value) =>
        Validator.TryValidateObject(value, new ValidationContext(value), new List<ValidationResult>(), true);
}
