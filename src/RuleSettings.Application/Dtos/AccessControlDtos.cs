using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Dtos;

public abstract class AuditResponse
{
    public string? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public string? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public string? DeleteBy { get; set; }
    public DateTime? DeleteDate { get; set; }
}

public class LoginRequest
{
    [Required] public string UserId { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public string UserId { get; set; } = string.Empty;
    public List<string> Groups { get; set; } = new();
    public List<string> Roles { get; set; } = new();
    public List<string> Menus { get; set; } = new();
}

public class MenuNavResponse
{
    public string Key { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? PageUrl { get; set; }
    public int SequenceNumber { get; set; }
    public int ModuleId { get; set; }
    public string? ModuleName { get; set; }
}

public class MeResponse
{
    public string UserId { get; set; } = string.Empty;
    public List<string> Groups { get; set; } = new();
    public List<string> Roles { get; set; } = new();
    public List<MenuNavResponse> Menus { get; set; } = new();
}

public class ModuleRequest
{
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    public int SequenceNumber { get; set; }
    [StringLength(200)] public string? PageUrl { get; set; }
    [StringLength(4000)] public string? MenuTableQuery { get; set; }
}

public class ModuleResponse : AuditResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SequenceNumber { get; set; }
    public string? PageUrl { get; set; }
    public string? MenuTableQuery { get; set; }
}

public class MenuItemRequest
{
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    public int SequenceNumber { get; set; }
    [Range(1, int.MaxValue)] public int ModuleId { get; set; }
    [StringLength(200)] public string? PageUrl { get; set; }
}

public class MenuItemResponse : AuditResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SequenceNumber { get; set; }
    public int ModuleId { get; set; }
    public string? ModuleName { get; set; }
    public string? PageUrl { get; set; }
}

public class RoleRequest
{
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    [StringLength(500)] public string? Description { get; set; }
}

public class RoleResponse : AuditResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class UserGroupRoleRequest
{
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    [StringLength(500)] public string? Description { get; set; }
}

public class UserGroupRoleResponse : AuditResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class MenuRoleRequest
{
    [Range(1, int.MaxValue)] public int RoleId { get; set; }
    [Required] public List<int> MenuItemIds { get; set; } = new();
}

public class MenuRoleResponse : AuditResponse
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public int MenuItemId { get; set; }
    public string? MenuItemName { get; set; }
    public string? PageUrl { get; set; }
}

public class UserGroupMenuRoleRequest
{
    [Range(1, int.MaxValue)] public int UserGroupId { get; set; }
    [Required] public List<int> RoleIds { get; set; } = new();
}

public class UserGroupMenuRoleResponse : AuditResponse
{
    public int Id { get; set; }
    public int UserGroupId { get; set; }
    public int RoleId { get; set; }
    public string? RoleName { get; set; }
}
