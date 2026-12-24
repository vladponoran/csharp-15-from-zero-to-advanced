// Listing 24.25: one class implementing the same generic interface twice
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var parser = new NumberParser();

IParser<int> asInt = parser;
IParser<double> asDouble = parser;
Console.WriteLine(asInt.Parse("1965") + 1);
Console.WriteLine(asDouble.Parse("12.40") * 2);

Console.WriteLine(Read.All<int>(parser, ["1", "2", "3"]));
Console.WriteLine(Read.All<double>(parser, ["0.5", "0.25"]));
Console.WriteLine(parser is IParser<int>);
Console.WriteLine(parser is IParser<long>);

interface IParser<T>
{
    T Parse(string text);
}

class NumberParser : IParser<int>, IParser<double>
{
    int IParser<int>.Parse(string text) => int.Parse(text, CultureInfo.InvariantCulture);

    double IParser<double>.Parse(string text) => double.Parse(text, CultureInfo.InvariantCulture);
}

static class Read
{
    public static string All<T>(IParser<T> parser, string[] texts)
    {
        var values = new T[texts.Length];
        for (int i = 0; i < texts.Length; i++)
        {
            values[i] = parser.Parse(texts[i]);
        }
        return $"{typeof(T).Name}[]: {string.Join(", ", values)}";
    }
}
