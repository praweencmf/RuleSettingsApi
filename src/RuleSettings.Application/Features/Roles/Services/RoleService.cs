using AutoMapper;

namespace RuleSettings.Application.Features.Roles.Services;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _roles;
    private readonly IMenuRoleRepository _menuRoles;
    private readonly IUserGroupMenuRoleRepository _userGroupMenuRoles;
    private readonly IMapper _mapper;
    private readonly ICurrentUser _user;

    public RoleService(
        IRoleRepository roles, IMenuRoleRepository menuRoles, IUserGroupMenuRoleRepository userGroupMenuRoles,
        IMapper mapper, ICurrentUser user)
    {
        _roles = roles;
        _menuRoles = menuRoles;
        _userGroupMenuRoles = userGroupMenuRoles;
        _mapper = mapper;
        _user = user;
    }

    public async Task<List<RoleResponse>> GetAsync(string? name)
    {
        var roles = string.IsNullOrWhiteSpace(name) ? await _roles.GetAllAsync() : await _roles.GetByNameAsync(name);
        return _mapper.Map<List<RoleResponse>>(roles.Where(r => !r.IsDeleted));
    }

    public async Task CreateAsync(RoleRequest request)
    {
        ServiceGuards.EnsureUnique(await _roles.GetByNameAsync(request.Name), 0, Messages.RoleNameExists);
        var role = _mapper.Map<Role>(request);
        role.CreateBy = _user.UserId;
        await _roles.AddAsync(role);
    }

    public async Task UpdateAsync(int id, RoleRequest request)
    {
        ServiceGuards.EnsureFound(await _roles.GetByIdAsync(id), nameof(Role), id);
        ServiceGuards.EnsureUnique(await _roles.GetByNameAsync(request.Name), id, Messages.RoleNameExists);
        var role = _mapper.Map<Role>(request);
        role.Id = id;
        role.UpdateBy = _user.UserId;
        await _roles.UpdateAsync(role);
    }

    public async Task DeleteAsync(int id)
    {
        ServiceGuards.EnsureFound(await _roles.GetByIdAsync(id), nameof(Role), id);
        if ((await _menuRoles.GetByRoleIdAsync(id)).Count > 0)
        {
            throw new ChildRecordsFoundException(Messages.RoleMenuDelete);
        }

        if ((await _userGroupMenuRoles.GetByRoleIdAsync(id)).Count > 0)
        {
            throw new ChildRecordsFoundException(Messages.RoleUserDelete);
        }

        await _roles.DeleteAsync(id, _user.UserId);
    }
}
