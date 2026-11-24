using AutoMapper;
using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.SpcLookups.Services;

public class SpcLookupService : ISpcLookupService
{
    private readonly IRuleTypeRepository _types;
    private readonly IRuleParameterRepository _parameters;
    private readonly IRuleMasterRepository _masters;
    private readonly IRuleGroupRepository _groups;
    private readonly IRuleDefinitionRepository _definitions;
    private readonly IMapper _mapper;

    public SpcLookupService(
        IRuleTypeRepository types, IRuleParameterRepository parameters, IRuleMasterRepository masters,
        IRuleGroupRepository groups, IRuleDefinitionRepository definitions, IMapper mapper)
    {
        _types = types;
        _parameters = parameters;
        _masters = masters;
        _groups = groups;
        _definitions = definitions;
        _mapper = mapper;
    }

    public async Task<List<RuleTypeResponse>> GetRuleTypesAsync() =>
        _mapper.Map<List<RuleTypeResponse>>(await _types.GetAllAsync());

    public async Task<List<RuleParameterResponse>> GetRuleParametersAsync(string? name) =>
        _mapper.Map<List<RuleParameterResponse>>(
            string.IsNullOrWhiteSpace(name) ? await _parameters.GetAllAsync() : await _parameters.GetByNameAsync(name));

    public async Task<List<RuleMasterResponse>> GetRuleMastersAsync(string? name)
    {
        var masters = string.IsNullOrWhiteSpace(name) ? await _masters.GetAllAsync() : await _masters.GetByNameAsync(name);
        var typeNames = (await _types.GetAllAsync()).ToDictionary(t => t.Id, t => t.Name);
        var responses = _mapper.Map<List<RuleMasterResponse>>(masters);
        responses.ForEach(r => r.TypeName = typeNames.GetValueOrDefault(r.TypeId));
        return responses;
    }

    public async Task<List<RuleGroupResponse>> GetRuleGroupsAsync(int? masterId) =>
        _mapper.Map<List<RuleGroupResponse>>(
            masterId is > 0 ? await _groups.GetByMasterIdAsync(masterId.Value) : await _groups.GetAllAsync());

    public async Task<List<RuleDefinitionResponse>> GetRuleDefinitionsAsync(int? groupId, int? parameterId)
    {
        var definitions = groupId is > 0
            ? await _definitions.GetByGroupIdAsync(groupId.Value)
            : parameterId is > 0
                ? await _definitions.GetByParameterIdAsync(parameterId.Value)
                : await _definitions.GetAllAsync();

        var parameterNames = (await _parameters.GetAllAsync()).ToDictionary(p => p.Id, p => p.Name);
        var responses = _mapper.Map<List<RuleDefinitionResponse>>(definitions);
        responses.ForEach(r => r.ParameterName = parameterNames.GetValueOrDefault(r.ParameterId));
        return responses;
    }
}
