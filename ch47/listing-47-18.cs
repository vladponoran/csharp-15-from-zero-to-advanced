#!/usr/bin/env dotnet
#:property PublishAot=false
// Listing 47.18: records from the lines of a text
using System.Globalization;
using System.Reflection;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
const string Books = """
    year;title;pages;added
    1965;Dune;412;2027-03-26
    1815;Emma;;2027-03-27
    1961;Solaris;204;
    """;
foreach (Book book in Table.Read<Book>(Books))
{
    Console.WriteLine(book);
}

const string Readers = """
    name;id;email
    Ana;1;ana@example.com
    Ion;two;
    """;
try
{
    foreach (Reader reader in Table.Read<Reader>(Readers))
    {
        Console.WriteLine(reader);
    }
}
catch (FormatException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

record Book(string Title, int Year, int? Pages, DateOnly? Added, string Language = "unknown");
record Reader(int Id, string Name);

static class Table
{
    // The columns are matched with the parameters of the constructor by their names. The order does not matter
    public static IEnumerable<T> Read<T>(string text)
    {
        string[] lines = text.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        string[] columns = lines[0].Split(';');
        ConstructorInfo constructor = typeof(T).GetConstructors().MaxBy(c => c.GetParameters().Length)!;
        ParameterInfo[] parameters = constructor.GetParameters();
        int[] places = [.. parameters.Select(p => Array.FindIndex(columns, c => c.Equals(p.Name, StringComparison.OrdinalIgnoreCase)))];

        foreach (string line in lines.Skip(1))
        {
            string[] fields = line.Split(';');
            var arguments = new object?[parameters.Length];
            for (int i = 0; i < parameters.Length; i++)
            {
                arguments[i] = places[i] >= 0 ? Convert(fields[places[i]], parameters[i])
                    : parameters[i].HasDefaultValue ? parameters[i].DefaultValue
                    : throw new FormatException($"there is no column {parameters[i].Name}");
            }
            yield return (T)constructor.Invoke(arguments);
        }
    }

    private static object? Convert(string field, ParameterInfo parameter)
    {
        Type? inner = Nullable.GetUnderlyingType(parameter.ParameterType);
        if (field == "" && inner is not null)
        {
            return null;
        }
        Type type = inner ?? parameter.ParameterType;
        if (type == typeof(string))
        {
            return field;
        }
        // int, DateOnly, Guid and many others have: static bool TryParse(string?, IFormatProvider?, out T)
        MethodInfo parse = type.GetMethod("TryParse", [typeof(string), typeof(IFormatProvider), type.MakeByRefType()])
            ?? throw new NotSupportedException($"{type.Name} cannot be read from a text");
        object?[] arguments = [field, CultureInfo.InvariantCulture, null];
        return (bool)parse.Invoke(null, arguments)! ? arguments[2]
            : throw new FormatException($"'{field}' is not a value for {parameter.Name} ({type.Name})");
    }
}
