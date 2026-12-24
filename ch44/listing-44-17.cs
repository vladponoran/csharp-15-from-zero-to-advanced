// Listing 44.17: from the lines of a log to objects
using System.Globalization;
using System.Text.RegularExpressions;

string log = """
    2027-03-26T07:30:12Z INFO  [desk-1] Ana borrowed "Dune" (978-0441013593)
    2027-03-26T07:31:40Z ERROR [mail] no answer after 3000 ms
    2027-03-26T07:31:41Z INFO  [desk-2] Ion returned "The Left Hand of Darkness"
    the printer is out of paper
    2027-03-26T07:45:00Z ERROR [mail] no answer after 4500 ms
    2027-13-26T07:50:00Z INFO  [desk-1] a line from a month that does not exist
    """;

var form = new Regex("""
    ^ (?<at> \d{4}-\d\d-\d\dT\d\d:\d\d:\d\dZ ) \s+
      (?<level> INFO | WARN | ERROR ) \s+
      \[ (?<source> [\w-]+ ) \] \s
      (?<message> .+ ) \z
    """, RegexOptions.IgnorePatternWhitespace);

var entries = new List<Entry>();
int number = 0;
foreach (string line in log.Split('\n', StringSplitOptions.TrimEntries))
{
    number++;
    if (form.Match(line) is { Success: true, Groups: var g }
        && DateTimeOffset.TryParseExact(g["at"].Value, "yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTimeOffset at))
    {
        entries.Add(new Entry(at, g["level"].Value, g["source"].Value, g["message"].Value));
    }
    else
    {
        Console.WriteLine($"line {number} is not an entry: {line}");
    }
}

foreach (var group in entries.GroupBy(e => (e.Level, e.Source)))
{
    Console.WriteLine($"{group.Key.Level,-5} {group.Key.Source,-6} {group.Count()}, last at {group.Max(e => e.At):HH:mm:ss}: {group.Last().Message}");
}
var waits = entries.Select(e => Regex.Match(e.Message, @"(\d+) ms")).Where(m => m.Success).Select(m => int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture));
Console.WriteLine($"average wait for the mail server: {waits.Average():0} ms");

record Entry(DateTimeOffset At, string Level, string Source, string Message);
