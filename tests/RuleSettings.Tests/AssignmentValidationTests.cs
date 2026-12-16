using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace RuleSettings.Tests;

public class AssignmentValidationTests
{
    /// <summary>Rejects invalid menu and role IDs before replacing existing assignments. Author: Praween Kumar.</summary>
    [Theory]
    [InlineData(-1, -1)]
    [InlineData(999, 999)]
    [InlineData(2, 11)]
    public async Task InvalidOrDeletedChildrenDoNotStartReplacement(int menuItemId, int roleId)
    {
        var fixture = new Fixture();
        await Assert.ThrowsAsync<ValidationException>(() => fixture.MenuService.SaveAsync(
            new MenuRoleRequest { RoleId = 10, MenuItemIds = [menuItemId] }));
        await Assert.ThrowsAsync<ValidationException>(() => fixture.GroupService.SaveAsync(
            new UserGroupMenuRoleRequest { UserGroupId = 20, RoleIds = [roleId] }));

        Assert.Equal(0, fixture.TransactionCount);
        Assert.Equal(0, fixture.MenuDeleteCount);
        Assert.Equal(0, fixture.GroupDeleteCount);
    }

    /// <summary>Rejects soft-deleted parents before changing assignments. Author: Praween Kumar.</summary>
    [Fact]
    public async Task DeletedParentsDoNotStartReplacement()
    {
        var fixture = new Fixture();
        await Assert.ThrowsAsync<NotFoundException>(() => fixture.MenuService.SaveAsync(
            new MenuRoleRequest { RoleId = 11, MenuItemIds = [1] }));
        await Assert.ThrowsAsync<NotFoundException>(() => fixture.GroupService.SaveAsync(
            new UserGroupMenuRoleRequest { UserGroupId = 21, RoleIds = [10] }));

        Assert.Equal(0, fixture.TransactionCount);
        Assert.Equal(0, fixture.MenuDeleteCount);
        Assert.Equal(0, fixture.GroupDeleteCount);
    }

    /// <summary>Preserves duplicate suppression and the legacy zero sentinel for clearing. Author: Praween Kumar.</summary>
    [Fact]
    public async Task ValidSelectionsDeduplicateAndZeroClears()
    {
        var fixture = new Fixture();
        await fixture.MenuService.SaveAsync(new MenuRoleRequest { RoleId = 10, MenuItemIds = [1, 1, 0] });
        await fixture.GroupService.SaveAsync(new UserGroupMenuRoleRequest { UserGroupId = 20, RoleIds = [10, 10, 0] });
        Assert.Equal([1], fixture.AddedMenuIds);
        Assert.Equal([10], fixture.AddedRoleIds);

        fixture.AddedMenuIds.Clear();
        fixture.AddedRoleIds.Clear();
        await fixture.MenuService.SaveAsync(new MenuRoleRequest { RoleId = 10, MenuItemIds = [0] });
        await fixture.GroupService.SaveAsync(new UserGroupMenuRoleRequest { UserGroupId = 20, RoleIds = [] });
        Assert.Empty(fixture.AddedMenuIds);
        Assert.Empty(fixture.AddedRoleIds);
        Assert.Equal(4, fixture.TransactionCount);
        Assert.Equal(2, fixture.MenuDeleteCount);
        Assert.Equal(2, fixture.GroupDeleteCount);
    }

    private sealed class Fixture : ICurrentUser
    {
        public int TransactionCount { get; private set; }
        public int MenuDeleteCount { get; private set; }
        public int GroupDeleteCount { get; private set; }
        public List<int> AddedMenuIds { get; } = [];
        public List<int> AddedRoleIds { get; } = [];
        public string UserId => "test-user";
        public IReadOnlyCollection<string> Groups => [];
        public IReadOnlyCollection<string> Roles => [];
        public IReadOnlyCollection<string> MenuKeys => [];
        public MenuRoleService MenuService { get; }
        public UserGroupMenuRoleService GroupService { get; }

        /// <summary>Sets up active/deleted children and records replacement calls. Author: Praween Kumar.</summary>
        public Fixture()
        {
            var roles = CreateProxy<IRoleRepository>((method, args) => method.Name switch
            {
                nameof(IRoleRepository.GetByIdAsync) => Task.FromResult<Role?>(
                    (int)args![0]! == 11 ? new Role { Id = 11, DeleteBy = "deleted" } : new Role { Id = 10 }),
                nameof(IRoleRepository.GetAllAsync) => Task.FromResult(new List<Role>
                {
                    new() { Id = 10 }, new() { Id = 11, DeleteBy = "deleted" }
                }),
                _ => throw new NotSupportedException(method.Name)
            });
            var menus = CreateProxy<IMenuItemRepository>((method, _) => method.Name switch
            {
                nameof(IMenuItemRepository.GetAllAsync) => Task.FromResult(new List<MenuItem>
                {
                    new() { Id = 1 }, new() { Id = 2, DeleteBy = "deleted" }
                }),
                _ => throw new NotSupportedException(method.Name)
            });
            var groups = CreateProxy<IUserGroupRoleRepository>((method, args) => method.Name switch
            {
                nameof(IUserGroupRoleRepository.GetByIdAsync) => Task.FromResult<UserGroupRole?>(
                    (int)args![0]! == 21 ? new UserGroupRole { Id = 21, DeleteBy = "deleted" } : new UserGroupRole { Id = 20 }),
                _ => throw new NotSupportedException(method.Name)
            });
            var menuRoles = CreateProxy<IMenuRoleRepository>((method, args) =>
            {
                if (method.Name == nameof(IMenuRoleRepository.DeleteByRoleIdAsync)) MenuDeleteCount++;
                else if (method.Name == nameof(IMenuRoleRepository.AddAsync)) AddedMenuIds.Add(((MenuRole)args![0]!).MenuItemId);
                else throw new NotSupportedException(method.Name);
                return Task.CompletedTask;
            });
            var groupRoles = CreateProxy<IUserGroupMenuRoleRepository>((method, args) =>
            {
                if (method.Name == nameof(IUserGroupMenuRoleRepository.DeleteByUserGroupIdAsync)) GroupDeleteCount++;
                else if (method.Name == nameof(IUserGroupMenuRoleRepository.AddAsync)) AddedRoleIds.Add(((UserGroupMenuRole)args![0]!).RoleId);
                else throw new NotSupportedException(method.Name);
                return Task.CompletedTask;
            });
            var unitOfWork = CreateProxy<IUnitOfWork>((method, args) =>
            {
                if (method.Name != nameof(IUnitOfWork.ExecuteInTransactionAsync)) throw new NotSupportedException(method.Name);
                TransactionCount++;
                return ((Func<Task>)args![0]!)();
            });
            MenuService = new MenuRoleService(menuRoles, menus, roles, unitOfWork, null!, this);
            GroupService = new UserGroupMenuRoleService(groupRoles, groups, roles, menuRoles, unitOfWork, null!, this);
        }
    }

    /// <summary>Creates a focused repository or unit-of-work fake. Author: Praween Kumar.</summary>
    private static T CreateProxy<T>(Func<MethodInfo, object?[]?, object?> handler) where T : class
    {
        var instance = DispatchProxy.Create<T, RepositoryProxy<T>>();
        ((RepositoryProxy<T>)(object)instance).Handler = handler;
        return instance;
    }

    public class RepositoryProxy<T> : DispatchProxy where T : class
    {
        public Func<MethodInfo, object?[]?, object?> Handler { get; set; } = null!;

        /// <summary>Forwards the selected repository call to its fake implementation. Author: Praween Kumar.</summary>
        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) =>
            Handler(targetMethod ?? throw new InvalidOperationException("Repository method missing."), args);
    }
}
