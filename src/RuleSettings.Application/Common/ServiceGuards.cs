using AutoMapper;

namespace RuleSettings.Application.Common;

internal static class ServiceGuards
{
    // A name is a duplicate when any record other than the one being saved already uses it.
    public static void EnsureUnique(IEnumerable<Entity> sameName, int id, string message)
    {
        if (sameName.Any(e => e.Id != id))
        {
            throw new DuplicateException(message);
        }
    }

    public static T EnsureFound<T>(T? entity, string name, int id) where T : class =>
        entity ?? throw new NotFoundException(name, id);
}
