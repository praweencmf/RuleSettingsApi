namespace RuleSettings.Domain.Entities;

public class RuleType : Entity
{
    public string Name { get; set; } = string.Empty;
    public string? Unit { get; set; }
}

public class RuleParameter : Entity
{
    public string Name { get; set; } = string.Empty;
}

public class RuleMaster : Entity
{
    public string Name { get; set; } = string.Empty;
    public int TypeId { get; set; }
}

public class RuleGroup : Entity
{
    public int MasterId { get; set; }
    public string? Criteria { get; set; }
}

public class RuleDefinition : Entity
{
    public int GroupId { get; set; }
    public int ParameterId { get; set; }
    public string? Value { get; set; }
}

public static class RuleTypeNames
{
    public const string SpcGroup = "SPC_GROUP";
    public const string SpcReference = "SPC_REFERENCE";
}

public static class RuleParameterNames
{
    public const string Facility = "Facility";
    public const string ProdLevel = "ProdLevel";
    public const string CheckFreq = "CheckFreq";
    public const string Product = "Product";
    public const string SeriesProduct = "SeriesProduct";
}
