using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.SpcLookups.Dtos;

public class RuleGroupResponse
{
    public int Id { get; set; }
    public int MasterId { get; set; }
    public string? Criteria { get; set; }
}
