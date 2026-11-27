using AutoMapper;

namespace RuleSettings.Application.Mapping;

public class ModulesProfile : Profile
{
    public ModulesProfile()
    {
        CreateMap<Module, ModuleResponse>();
        CreateMap<ModuleRequest, Module>().IgnoreEntityFields();
    }
}
