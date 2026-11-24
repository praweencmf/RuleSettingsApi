namespace RuleSettings.Domain.Entities;

public abstract class Entity
{
    public int Id { get; set; }
    public string? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public string? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public string? DeleteBy { get; set; }
    public DateTime? DeleteDate { get; set; }

    public bool IsDeleted => !string.IsNullOrEmpty(DeleteBy);
}
