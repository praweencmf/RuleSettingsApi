using AutoMapper;
using RuleSettings.Domain.Entities;

namespace RuleSettings.Application.Mapping;

internal static class MappingExtensions
{
    // Id and audit columns are never taken from a request; services set them explicitly.
    public static IMappingExpression<TSource, TEntity> IgnoreEntityFields<TSource, TEntity>(
        this IMappingExpression<TSource, TEntity> map) where TEntity : Entity => map
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreateBy, o => o.Ignore())
            .ForMember(d => d.CreateDate, o => o.Ignore())
            .ForMember(d => d.UpdateBy, o => o.Ignore())
            .ForMember(d => d.UpdateDate, o => o.Ignore())
            .ForMember(d => d.DeleteBy, o => o.Ignore())
            .ForMember(d => d.DeleteDate, o => o.Ignore());
}
