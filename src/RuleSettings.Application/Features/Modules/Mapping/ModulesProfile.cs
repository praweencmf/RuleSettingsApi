using AutoMapper;

namespace RuleSettings.Application.Features.Modules.Mapping;

public class ModulesProfile : Profile
{
    public ModulesProfile()
    {
        CreateMap<Module, ModuleResponse>();
        CreateMap<ModuleRequest, Module>().IgnoreEntityFields();
    }
}
