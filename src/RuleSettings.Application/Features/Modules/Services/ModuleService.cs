using AutoMapper;

namespace RuleSettings.Application.Features.Modules.Services;

public class ModuleService : IModuleService
{
    private readonly IModuleRepository _modules;
    private readonly IMenuItemRepository _menuItems;
    private readonly IMapper _mapper;
    private readonly ICurrentUser _user;

    public ModuleService(IModuleRepository modules, IMenuItemRepository menuItems, IMapper mapper, ICurrentUser user)
    {
        _modules = modules;
        _menuItems = menuItems;
        _mapper = mapper;
        _user = user;
    }

    public async Task<List<ModuleResponse>> GetAsync(string? name)
    {
        var modules = string.IsNullOrWhiteSpace(name) ? await _modules.GetAllAsync() : await _modules.GetByNameAsync(name);
        return _mapper.Map<List<ModuleResponse>>(modules);
    }

    public async Task CreateAsync(ModuleRequest request)
    {
        ServiceGuards.EnsureUnique(await _modules.GetByNameAsync(request.Name), 0, Messages.ModuleNameExists);
        var module = _mapper.Map<Module>(request);
        module.CreateBy = _user.UserId;
        await _modules.AddAsync(module);
    }

    public async Task UpdateAsync(int id, ModuleRequest request)
    {
        ServiceGuards.EnsureFound(await _modules.GetByIdAsync(id), nameof(Module), id);
        ServiceGuards.EnsureUnique(await _modules.GetByNameAsync(request.Name), id, Messages.ModuleNameExists);
        var module = _mapper.Map<Module>(request);
        module.Id = id;
        module.UpdateBy = _user.UserId;
        await _modules.UpdateAsync(module);
    }

    public async Task DeleteAsync(int id)
    {
        ServiceGuards.EnsureFound(await _modules.GetByIdAsync(id), nameof(Module), id);
        if ((await _menuItems.GetActiveByModuleIdAsync(id)).Count > 0)
        {
            throw new ChildRecordsFoundException(Messages.ModuleDelete);
        }

        await _modules.DeleteAsync(id, _user.UserId);
    }
}
