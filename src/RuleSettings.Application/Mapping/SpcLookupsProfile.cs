using AutoMapper;

namespace RuleSettings.Application.Mapping;

public class SpcLookupsProfile : Profile
{
    public SpcLookupsProfile()
    {
        CreateMap<RuleType, RuleTypeResponse>();
        CreateMap<RuleParameter, RuleParameterResponse>();
        CreateMap<RuleMaster, RuleMasterResponse>().ForMember(d => d.TypeName, o => o.Ignore());
        CreateMap<RuleGroup, RuleGroupResponse>();
        CreateMap<RuleDefinition, RuleDefinitionResponse>().ForMember(d => d.ParameterName, o => o.Ignore());
    }
}
