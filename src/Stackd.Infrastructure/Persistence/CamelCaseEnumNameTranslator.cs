using Npgsql;

namespace Stackd.Infrastructure.Persistence;

// Маппинг имён значений .NET enum в метки PG enum по camelCase
// (Todo -> todo, InProgress -> inProgress, Done -> done, Archived -> archived),
// чтобы соответствовать схеме status_category из dbdiagram.
public sealed class CamelCaseEnumNameTranslator : INpgsqlNameTranslator
{
    public string TranslateTypeName(string clrName) => clrName;

    public string TranslateMemberName(string clrName) => ToCamelCase(clrName);

    private static string ToCamelCase(string value)
    {
        if (string.IsNullOrEmpty(value) || char.IsLower(value[0]))
        {
            return value;
        }

        Span<char> buffer = stackalloc char[value.Length];
        value.CopyTo(buffer);
        buffer[0] = char.ToLowerInvariant(buffer[0]);
        return new string(buffer);
    }
}
