using System.Data;
using RuleSettings.Domain.Entities;

namespace RuleSettings.Infrastructure.Data;

// One result row with case-insensitive column access; missing or NULL columns yield the default value.
public sealed class DbRow
{
    private readonly Dictionary<string, object?> _values;

    private DbRow(Dictionary<string, object?> values)
    {
        _values = values;
    }

    public static DbRow From(IDataRecord record)
    {
        var values = new Dictionary<string, object?>(record.FieldCount, StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < record.FieldCount; i++)
        {
            values[record.GetName(i)] = record.IsDBNull(i) ? null : record.GetValue(i);
        }

        return new DbRow(values);
    }

    public static DbRow FromValues(IDictionary<string, object?> values) =>
        new(new Dictionary<string, object?>(values, StringComparer.OrdinalIgnoreCase));

    public T? Get<T>(string column) => Convert<T>(_values.GetValueOrDefault(column));

    // Audit columns carry the table prefix (e.g. SMO_CREATEBY), so they are matched by suffix.
    public T? GetBySuffix<T>(string suffix)
    {
        var key = _values.Keys.FirstOrDefault(k => k.EndsWith(suffix, StringComparison.OrdinalIgnoreCase));
        return key is null ? default : Convert<T>(_values[key]);
    }

    public TEntity Audit<TEntity>(TEntity entity) where TEntity : Entity
    {
        entity.CreateBy = GetBySuffix<string>("CREATEBY");
        entity.CreateDate = GetBySuffix<DateTime?>("CREATEDATE");
        entity.UpdateBy = GetBySuffix<string>("UPDATEBY");
        entity.UpdateDate = GetBySuffix<DateTime?>("UPDATEDATE");
        entity.DeleteBy = GetBySuffix<string>("DELETEBY");
        entity.DeleteDate = GetBySuffix<DateTime?>("DELETEDATE");
        return entity;
    }

    private static T? Convert<T>(object? value)
    {
        if (value is null)
        {
            return default;
        }

        var type = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
        return (T)System.Convert.ChangeType(value, type, System.Globalization.CultureInfo.InvariantCulture);
    }
}
