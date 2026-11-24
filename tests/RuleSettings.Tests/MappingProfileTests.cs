using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using RuleSettings.Application.Features.Modules.Mapping;

namespace RuleSettings.Tests;

public class MappingProfileTests
{
    [Fact]
    public void Profiles_AreValid()
    {
        var config = new MapperConfiguration(
            cfg => cfg.AddMaps(typeof(ModulesProfile).Assembly), NullLoggerFactory.Instance);

        config.AssertConfigurationIsValid();
    }
}
