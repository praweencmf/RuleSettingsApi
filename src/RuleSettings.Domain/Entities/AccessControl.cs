namespace RuleSettings.Domain.Entities;

public class Module : Entity
{
    public string Name { get; set; } = string.Empty;
    public int SequenceNumber { get; set; }
    public string? PageUrl { get; set; }
    public string? MenuTableQuery { get; set; }
}

public class MenuItem : Entity
{
    public string Name { get; set; } = string.Empty;
    public int SequenceNumber { get; set; }
    public int ModuleId { get; set; }
    public string? PageUrl { get; set; }

    // Page key used for access control, e.g. "~/Forms/Admin/Modules.aspx" -> "Modules".
    public string PageKey => string.IsNullOrWhiteSpace(PageUrl)
        ? string.Empty
        : Path.GetFileNameWithoutExtension(PageUrl.Trim());
}

public class Role : Entity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class UserGroupRole : Entity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class MenuRole : Entity
{
    public int RoleId { get; set; }
    public int MenuItemId { get; set; }
}

public class UserGroupMenuRole : Entity
{
    public int UserGroupId { get; set; }
    public int RoleId { get; set; }
}
