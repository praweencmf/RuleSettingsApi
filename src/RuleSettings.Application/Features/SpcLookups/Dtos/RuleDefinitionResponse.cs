using System.ComponentModel.DataAnnotations;

namespace RuleSettings.Application.Features.SpcLookups.Dtos;

public class RuleDefinitionResponse
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public int ParameterId { get; set; }
    public string? ParameterName { get; set; }
    public string? Value { get; set; }
}
