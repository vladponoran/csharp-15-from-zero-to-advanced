// Listing 44.16: groups and their captures
using System.Text.RegularExpressions;

var loan = new Regex(@"(?<title>\w+) to (?<reader>\w+)(?: until (?<date>[\d-]+))?");
foreach (string line in new[] { "Dune to Ana until 2027-04-16", "Kim to Ion" })
{
    Match m = loan.Match(line);
    Group date = m.Groups["date"];
    Console.WriteLine($"{m.Groups["title"].Value} / {m.Groups["reader"].Value} / {(date.Success ? $"{date.Value} at {date.Index}" : "no date")}");
}

// Numbers and names
var mixed = new Regex(@"(?<year>\d+)-(\d+)-(?<day>\d+) (\w+)");
Match parts = mixed.Match("2027-04-16 noon");
Console.WriteLine(string.Join(", ", parts.Groups.Values.Select(g => $"{g.Name} = {g.Value}")));

// A name with a mistake is no error
Console.WriteLine($"'dya': Success {parts.Groups["dya"].Success}, Value '{parts.Groups["dya"].Value}', number for it: {mixed.GroupNumberFromName("dya")}");

// A group inside a repetition is used several times. Value is what it found last
Match list = Regex.Match("Kim: Ana, Ion, Mia", @"(?<title>\w+): (?:(?<reader>\w+)(?:, )?)+");
Group readers = list.Groups["reader"];
Console.WriteLine($"Value: {readers.Value}; Captures: {string.Join(" + ", readers.Captures.Select(c => $"{c.Value} at {c.Index}"))}");
