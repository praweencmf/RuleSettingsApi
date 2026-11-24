using AutoMapper;

namespace RuleSettings.Application.Features.UserGroupRoles.Services;

public class UserGroupRoleService : IUserGroupRoleService
{
    private readonly IUserGroupRoleRepository _userGroups;
    private readonly IMapper _mapper;
    private readonly ICurrentUser _user;

    public UserGroupRoleService(IUserGroupRoleRepository userGroups, IMapper mapper, ICurrentUser user)
    {
        _userGroups = userGroups;
        _mapper = mapper;
        _user = user;
    }

    public async Task<List<UserGroupRoleResponse>> GetAsync(string? name)
    {
        var groups = string.IsNullOrWhiteSpace(name) ? await _userGroups.GetAllAsync() : await _userGroups.GetByNameAsync(name);
        return _mapper.Map<List<UserGroupRoleResponse>>(groups.Where(g => !g.IsDeleted));
    }

    public async Task CreateAsync(UserGroupRoleRequest request)
    {
        ServiceGuards.EnsureUnique(await _userGroups.GetByNameAsync(request.Name), 0, Messages.UserGroupNameExists);
        var group = _mapper.Map<UserGroupRole>(request);
        group.CreateBy = _user.UserId;
        await _userGroups.AddAsync(group);
    }

    public async Task UpdateAsync(int id, UserGroupRoleRequest request)
    {
        ServiceGuards.EnsureFound(await _userGroups.GetByIdAsync(id), nameof(UserGroupRole), id);
        ServiceGuards.EnsureUnique(await _userGroups.GetByNameAsync(request.Name), id, Messages.UserGroupNameExists);
        var group = _mapper.Map<UserGroupRole>(request);
        group.Id = id;
        group.UpdateBy = _user.UserId;
        await _userGroups.UpdateAsync(group);
    }

    public async Task DeleteAsync(int id)
    {
        ServiceGuards.EnsureFound(await _userGroups.GetByIdAsync(id), nameof(UserGroupRole), id);
        await _userGroups.DeleteAsync(id, _user.UserId);
    }
}
