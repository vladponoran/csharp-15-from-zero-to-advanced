using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;

namespace Library;

// A property that is written into a list for others. What has no column stays in the library.
[AttributeUsage(AttributeTargets.Property)]
public sealed class ColumnAttribute(string name) : Attribute
{
    public string Name { get; } = name;
    public string? Format { get; set; }
}

public sealed record LateLoan(
    [property: Column("number")] string Isbn,
    [property: Column("title")] string Title,
    [property: Column("due", Format = "yyyy-MM-dd")] DateOnly Due,
    [property: Column("fine", Format = "0.00")] decimal Fine,
    string MemberName);                                                       // nobody else needs to know this

// The lines that Fields.Split reads, from objects of any class with columns.
public static class Export
{
    public static IEnumerable<string> Lines<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(IEnumerable<T> items)
    {
        // Searched once for the whole list, not once for each object
        (PropertyInfo Property, ColumnAttribute Column)[] columns =
        [
            .. from property in typeof(T).GetProperties()
               let column = property.GetCustomAttribute<ColumnAttribute>()
               where column is not null
               select (property, column),
        ];
        if (columns is [])
        {
            throw new ArgumentException($"{typeof(T).Name} has no property with [Column]");
        }
        return [Join(columns.Select(c => c.Column.Name)), .. items.Select(item => Join(columns.Select(c => Text(c.Property.GetValue(item), c.Column.Format))))];
    }

    private static string Text(object? value, string? format) =>
        value is IFormattable formattable ? formattable.ToString(format, CultureInfo.InvariantCulture) : value?.ToString() ?? "";

    private static string Join(IEnumerable<string> fields) =>
        string.Join(';', fields.Select(field => field.AsSpan().ContainsAny(';', '"') ? $"\"{field.Replace("\"", "\"\"")}\"" : field));
}
