// Listing 44.15: questions to a Regex
using System.Text.RegularExpressions;

string text = "Dune 1965, Kim 1901, Emma 1815";
var year = new Regex(@"\d{4}");

Console.WriteLine($"IsMatch: {year.IsMatch(text)}, Count: {year.Count(text)}");

Match m = year.Match(text);
Console.WriteLine($"Match:   {m.Value} at {m.Index}, length {m.Length}, so it is text[{m.Index}..{m.Index + m.Length}] = {text[m.Index..(m.Index + m.Length)]}");

while (m.Success)                                                  // one after the other
{
    Console.Write($"{m.Value} ");
    m = m.NextMatch();
}
Console.WriteLine($"\nat the end: Success {m.Success}, Value '{m.Value}', the same object: {ReferenceEquals(m, Match.Empty)}");

foreach (Match one in year.Matches(text))
{
    Console.Write($"{one.Index}: {one.Value}; ");
}
Console.WriteLine($"\nfrom position 6: {year.Match(text, 6).Value}");

// A MatchCollection searches only when somebody asks for the next match
MatchCollection all = year.Matches(text);
Console.WriteLine($"first of all: {all[0].Value}; now the rest is found too: {all.Count}");
Console.WriteLine($"with LINQ: {all.Select(y => int.Parse(y.Value)).Max()}");

Console.WriteLine($"the pattern: {year}, options: {year.Options}");
try
{
    year.IsMatch(null!);
}
catch (ArgumentNullException e)
{
    Console.WriteLine(e.Message);
}
