using AutoMapper;

namespace RuleSettings.Application.Features.SpcRuleSettings.Mapping;

public class SpcRuleSettingsProfile : Profile
{
    public SpcRuleSettingsProfile()
    {
        CreateMap<SpcRuleSetting, SpcRuleResponse>();
        CreateMap<SpcRuleRequest, SpcRuleSetting>()
            .IgnoreEntityFields()
            .ForMember(d => d.RuleTypeId, o => o.Ignore());

        CreateMap<ProtosData, ProductResponse>()
            .ForMember(d => d.IsSelected, o => o.Ignore())
            .ForMember(d => d.SelectedSeriesProducts, o => o.Ignore());
    }
}
