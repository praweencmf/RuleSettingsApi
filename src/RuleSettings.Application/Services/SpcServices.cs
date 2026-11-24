using System.ComponentModel.DataAnnotations;
using AutoMapper;
using RuleSettings.Application.Abstractions;
using RuleSettings.Application.Common;
using RuleSettings.Application.Dtos;
using RuleSettings.Application.Exceptions;
using RuleSettings.Application.Repositories;
using RuleSettings.Domain.Entities;

namespace RuleSettings.Application.Services;

public class SpcRuleService : ISpcRuleService
{
    private readonly IRuleMasterRepository _masters;
    private readonly IRuleGroupRepository _groups;
    private readonly IRuleDefinitionRepository _definitions;
    private readonly IRuleTypeRepository _types;
    private readonly IRuleParameterRepository _parameters;
    private readonly IProtosDataRepository _protos;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUser _user;

    public SpcRuleService(
        IRuleMasterRepository masters, IRuleGroupRepository groups, IRuleDefinitionRepository definitions,
        IRuleTypeRepository types, IRuleParameterRepository parameters, IProtosDataRepository protos,
        IUnitOfWork unitOfWork, IMapper mapper, ICurrentUser user)
    {
        _masters = masters;
        _groups = groups;
        _definitions = definitions;
        _types = types;
        _parameters = parameters;
        _protos = protos;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _user = user;
    }

    public async Task<List<SpcRuleResponse>> GetAllAsync()
    {
        var types = (await _types.GetAllAsync()).ToDictionary(t => t.Id, t => t.Name);
        var parameterNames = (await _parameters.GetAllAsync()).ToDictionary(p => p.Id, p => p.Name);
        var settings = new List<SpcRuleSetting>();

        foreach (var master in await _masters.GetAllAsync())
        {
            var setting = new SpcRuleSetting
            {
                Id = master.Id,
                Name = master.Name,
                RuleTypeId = master.TypeId,
                CheckType = types.GetValueOrDefault(master.TypeId, string.Empty),
                UpdateBy = master.UpdateBy,
                UpdateDate = master.UpdateDate
            };

            foreach (var group in await _groups.GetByMasterIdAsync(master.Id))
            {
                var values = (await _definitions.GetByGroupIdAsync(group.Id))
                    .GroupBy(d => parameterNames.GetValueOrDefault(d.ParameterId, string.Empty))
                    .ToDictionary(g => g.Key, g => g.First().Value);

                setting.Criteria = group.Criteria;
                setting.Facility = values.GetValueOrDefault(RuleParameterNames.Facility) ?? string.Empty;
                setting.ProdLevel = values.GetValueOrDefault(RuleParameterNames.ProdLevel) ?? string.Empty;
                setting.CheckFreq = int.TryParse(values.GetValueOrDefault(RuleParameterNames.CheckFreq), out var freq) ? freq : 0;
                setting.Product = values.GetValueOrDefault(RuleParameterNames.Product);
                if (setting.Product is not null)
                {
                    setting.Products.Add(setting.Product);
                }

                if (values.GetValueOrDefault(RuleParameterNames.SeriesProduct) is { } series)
                {
                    setting.SeriesProducts = series.Split(',').ToList();
                }
            }

            settings.Add(setting);
        }

        return _mapper.Map<List<SpcRuleResponse>>(settings);
    }

    public async Task<FacilityProdLevelResponse> GetFacilitiesAsync()
    {
        var data = await _protos.GetFacilityProdLevelsAsync();
        return new FacilityProdLevelResponse
        {
            Facilities = data.Select(d => d.Facility).OfType<string>().Distinct().ToList(),
            ProdLevels = data.Select(d => d.ProdLevel).OfType<string>().Distinct().ToList()
        };
    }

    public async Task<List<ProductResponse>> GetProductsAsync(string facility, string prodLevel, int masterId)
    {
        var products = (await _protos.GetProductsAsync(facility, prodLevel)).OrderBy(p => p.Product, StringComparer.Ordinal).ToList();
        var responses = _mapper.Map<List<ProductResponse>>(products);
        if (masterId <= 0)
        {
            return responses;
        }

        var master = ServiceGuards.EnsureFound(await _masters.GetByIdAsync(masterId), nameof(RuleMaster), masterId);
        var typeName = (await _types.GetAllAsync()).FirstOrDefault(t => t.Id == master.TypeId)?.Name;
        var parameterNames = (await _parameters.GetAllAsync()).ToDictionary(p => p.Id, p => p.Name);
        var selected = new List<(string Product, List<string>? Series)>();

        foreach (var group in await _groups.GetByMasterIdAsync(masterId))
        {
            var values = (await _definitions.GetByGroupIdAsync(group.Id))
                .GroupBy(d => parameterNames.GetValueOrDefault(d.ParameterId, string.Empty))
                .ToDictionary(g => g.Key, g => g.First().Value);

            if (values.GetValueOrDefault(RuleParameterNames.Product) is { Length: > 0 } product)
            {
                var series = typeName == RuleTypeNames.SpcReference
                    ? values.GetValueOrDefault(RuleParameterNames.SeriesProduct)?.Split(',').ToList()
                    : null;
                selected.Add((product, series));
            }
        }

        foreach (var (product, series) in selected)
        {
            var response = responses.FirstOrDefault(r => r.Product == product);
            if (response is not null)
            {
                response.IsSelected = true;
                response.SelectedSeriesProducts = series;
            }
        }

        return responses;
    }

    public async Task<SpcRuleResponse> CreateAsync(SpcRuleRequest request)
    {
        var id = await SaveAsync(0, request);
        return ToResponse(id, request);
    }

    public async Task<SpcRuleResponse> UpdateAsync(int id, SpcRuleRequest request)
    {
        ServiceGuards.EnsureFound(await _masters.GetByIdAsync(id), nameof(RuleMaster), id);
        await SaveAsync(id, request);
        return ToResponse(id, request);
    }

    public async Task DeleteAsync(int id)
    {
        ServiceGuards.EnsureFound(await _masters.GetByIdAsync(id), nameof(RuleMaster), id);
        var groups = await _groups.GetByMasterIdAsync(id);

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            foreach (var group in groups)
            {
                await DeleteGroupAsync(group);
            }

            await _masters.DeleteAsync(id, _user.UserId);
        });
    }

    private async Task<int> SaveAsync(int id, SpcRuleRequest request)
    {
        var isReference = request.CheckType == RuleTypeNames.SpcReference;
        if (isReference ? string.IsNullOrWhiteSpace(request.Product) : request.Products.Count == 0)
        {
            throw new ValidationException(isReference ? "Product is required for SPC_REFERENCE." : "At least one product is required for SPC_GROUP.");
        }

        ServiceGuards.EnsureUnique(await _masters.GetByNameAsync(request.Name), id, Messages.SpcNameExists);

        var parameters = await _parameters.GetAllAsync();
        int ParameterId(string name) =>
            parameters.FirstOrDefault(p => p.Name == name)?.Id ?? throw new NotFoundException($"Rule parameter '{name}' is not configured.");

        var parameterIds = new RuleParameterIds(
            ParameterId(RuleParameterNames.Facility), ParameterId(RuleParameterNames.ProdLevel), ParameterId(RuleParameterNames.CheckFreq),
            ParameterId(RuleParameterNames.Product), ParameterId(RuleParameterNames.SeriesProduct));

        var existingGroups = id == 0 ? new List<RuleGroup>() : await _groups.GetByMasterIdAsync(id);

        // Products already used by other rules (this rule's own products are excluded when editing).
        var usedProducts = (await _definitions.GetByParameterIdAsync(parameterIds.Product)).Select(d => d.Value).ToList();
        foreach (var group in existingGroups)
        {
            var own = (await _definitions.GetByGroupIdAsync(group.Id)).Where(d => d.ParameterId == parameterIds.Product).Select(d => d.Value);
            usedProducts = usedProducts.Except(own).ToList();
        }

        var requested = request.Products.Concat(isReference ? new[] { request.Product! } : Array.Empty<string>()).Distinct();
        var conflicts = usedProducts.Intersect(requested).ToList();
        if (conflicts.Count > 0)
        {
            throw new DuplicateException($"Selected product(s) {string.Join(",", conflicts)} already exists in other Rules.");
        }

        var ruleType = (await _types.GetAllAsync()).FirstOrDefault(t => t.Name == request.CheckType)
            ?? throw new NotFoundException($"Rule type '{request.CheckType}' was not found.");

        var masterId = id;
        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            if (id == 0)
            {
                masterId = await _masters.AddAsync(new RuleMaster { Name = request.Name, TypeId = ruleType.Id, CreateBy = _user.UserId });
            }
            else
            {
                await _masters.UpdateAsync(new RuleMaster { Id = id, Name = request.Name, TypeId = ruleType.Id, UpdateBy = _user.UserId });
                foreach (var group in existingGroups)
                {
                    await DeleteGroupAsync(group);
                }
            }

            if (isReference)
            {
                await AddGroupAsync(masterId, request, request.Product!, string.Join(",", request.SeriesProducts), parameterIds);
            }
            else
            {
                foreach (var product in request.Products)
                {
                    await AddGroupAsync(masterId, request, product, null, parameterIds);
                }
            }
        });

        return masterId;
    }

    private async Task DeleteGroupAsync(RuleGroup group)
    {
        foreach (var definition in await _definitions.GetByGroupIdAsync(group.Id))
        {
            await _definitions.DeleteAsync(definition.Id, _user.UserId);
        }

        await _groups.DeleteAsync(group.Id, _user.UserId);
    }

    private async Task AddGroupAsync(int masterId, SpcRuleRequest request, string product, string? series, RuleParameterIds ids)
    {
        var groupId = await _groups.AddAsync(new RuleGroup { MasterId = masterId, Criteria = request.Criteria, CreateBy = _user.UserId });

        var values = new List<(int ParameterId, string? Value)>
        {
            (ids.Facility, request.Facility),
            (ids.ProdLevel, request.ProdLevel),
            (ids.CheckFreq, request.CheckFreq.ToString()),
            (ids.Product, product)
        };
        if (series is not null)
        {
            values.Add((ids.SeriesProduct, series));
        }

        foreach (var (parameterId, value) in values)
        {
            await _definitions.AddAsync(new RuleDefinition { GroupId = groupId, ParameterId = parameterId, Value = value, CreateBy = _user.UserId });
        }
    }

    private SpcRuleResponse ToResponse(int id, SpcRuleRequest request)
    {
        var setting = _mapper.Map<SpcRuleSetting>(request);
        setting.Id = id;
        setting.UpdateBy = _user.UserId;
        return _mapper.Map<SpcRuleResponse>(setting);
    }

    private sealed record RuleParameterIds(int Facility, int ProdLevel, int CheckFreq, int Product, int SeriesProduct);
}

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
