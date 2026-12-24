// Listing 44.19: a method decides about each replacement
using System.Globalization;
using System.Text.RegularExpressions;

// A calculation, which no replacement text could do
Console.WriteLine(Regex.Replace("Dune 12 EUR, Kim 9 EUR", @"\d+(?= EUR)", m => (int.Parse(m.Value) * 2).ToString(CultureInfo.InvariantCulture)));

// Dates that are real get a new form, all others stay as they are
string letter = "Your books are due on 2027-04-16 and 2027-02-30.";
Console.WriteLine(Regex.Replace(letter, @"\b\d{4}-\d\d-\d\d\b", LongDate));

// A template: {name}, or {name:format}
var values = new Dictionary<string, object> { ["reader"] = "Ana", ["title"] = "Dune", ["days"] = 3, ["fine"] = 0.75m };
string template = "Dear {reader}, {title} is {days} days late. The fine is {fine:0.00} EUR. {sender}";
var unknown = new List<string>();
Console.WriteLine(Regex.Replace(template, @"\{(?<name>\w+)(?::(?<format>[^}]+))?\}", m =>
{
    if (!values.TryGetValue(m.Groups["name"].Value, out object? value))
    {
        unknown.Add(m.Groups["name"].Value);
        return m.Value;
    }
    return value is IFormattable f ? f.ToString(m.Groups["format"].Value, CultureInfo.InvariantCulture) : $"{value}";
}));
Console.WriteLine($"unknown: {string.Join(", ", unknown)}");

static string LongDate(Match m) =>
    DateOnly.TryParseExact(m.Value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly day)
        ? day.ToString("d MMMM yyyy", CultureInfo.InvariantCulture)
        : m.Value;
