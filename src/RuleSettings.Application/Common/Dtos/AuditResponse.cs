using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Common.Dtos;

public abstract class AuditResponse
{
    public string? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public string? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public string? DeleteBy { get; set; }
    public DateTime? DeleteDate { get; set; }
}
