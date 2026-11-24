namespace RuleSettings.Domain.Entities;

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
