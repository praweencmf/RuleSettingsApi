namespace RuleSettings.Application.Common;

public static class Messages
{
    public const string ModuleNameExists = "Module Name already exists.";
    public const string ModuleDelete = "Module can't be deleted because it is associated with Menu Item(s).";
    public const string MenuItemNameExists = "Menu Item Name already exists.";
    public const string MenuItemDelete = "Menu Item can't be deleted because it is associated with Role(s).";
    public const string RoleNameExists = "Role Name already exists.";
    public const string RoleMenuDelete = "Role can't be deleted because it is associated with Menu Role(s).";
    public const string RoleUserDelete = "Role can't be deleted because it is associated with User(s).";
    public const string UserGroupNameExists = "User Group Name already exists.";
    public const string SpcNameExists = "SPC Settings Group Name already exists.";
}

public static class MenuKeys
{
    public const string Modules = "Modules";
    public const string MenuItems = "MenuItems";
    public const string Roles = "Roles";
    public const string MenuRole = "MenuRole";
    public const string UserGroupRole = "UserGroupRole";
    public const string UserGroupMenuRole = "UserGroupMenuRole";
    public const string SpcRuleSettings = "SPCRuleSettings";

    public static readonly string[] All =
    {
        Modules, MenuItems, Roles, MenuRole, UserGroupRole, UserGroupMenuRole, SpcRuleSettings
    };
}

public static class ClaimNames
{
    public const string Group = "group";
    public const string Role = "role";
    public const string Menu = "menu";
}
