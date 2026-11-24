using AutoMapper;
using RuleSettings.Application.Dtos;
using RuleSettings.Domain.Entities;

namespace RuleSettings.Application.Mapping;

public class AccessControlProfile : Profile
{
    public AccessControlProfile()
    {
        CreateMap<Module, ModuleResponse>();
        CreateMap<ModuleRequest, Module>().IgnoreEntityFields();

        CreateMap<MenuItem, MenuItemResponse>().ForMember(d => d.ModuleName, o => o.Ignore());
        CreateMap<MenuItemRequest, MenuItem>().IgnoreEntityFields();

        CreateMap<Role, RoleResponse>();
        CreateMap<RoleRequest, Role>().IgnoreEntityFields();

        CreateMap<UserGroupRole, UserGroupRoleResponse>();
        CreateMap<UserGroupRoleRequest, UserGroupRole>().IgnoreEntityFields();

        CreateMap<MenuRole, MenuRoleResponse>()
            .ForMember(d => d.MenuItemName, o => o.Ignore())
            .ForMember(d => d.PageUrl, o => o.Ignore());

        CreateMap<UserGroupMenuRole, UserGroupMenuRoleResponse>()
            .ForMember(d => d.RoleName, o => o.Ignore());
    }
}

public class SpcProfile : Profile
{
    public SpcProfile()
    {
        CreateMap<RuleType, RuleTypeResponse>();
        CreateMap<RuleParameter, RuleParameterResponse>();
        CreateMap<RuleMaster, RuleMasterResponse>().ForMember(d => d.TypeName, o => o.Ignore());
        CreateMap<RuleGroup, RuleGroupResponse>();
        CreateMap<RuleDefinition, RuleDefinitionResponse>().ForMember(d => d.ParameterName, o => o.Ignore());

        CreateMap<SpcRuleSetting, SpcRuleResponse>();
        CreateMap<SpcRuleRequest, SpcRuleSetting>()
            .IgnoreEntityFields()
            .ForMember(d => d.RuleTypeId, o => o.Ignore());

        CreateMap<ProtosData, ProductResponse>()
            .ForMember(d => d.Product, o => o.MapFrom(s => s.Product))
            .ForMember(d => d.IsSelected, o => o.Ignore())
            .ForMember(d => d.SelectedSeriesProducts, o => o.Ignore());
    }
}
