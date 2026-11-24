using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.SpcLookups.Dtos;

public class RuleParameterResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
