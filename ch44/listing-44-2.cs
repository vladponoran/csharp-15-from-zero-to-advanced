// Listing 44.2: characters that stand for themselves, and characters that do not
using System.Text.RegularExpressions;

string text = @"1.5 + 1x5 = C:\data\new (costs $3)";

Show("data");                                                      // letters and digits stand for themselves
Show("1.5");                                                       // a dot is any character
Show(@"1\.5");                                                     // a dot is a dot
Show(@"\$3");
Show(@"\(costs \$3\)");
Show(@"C:\\data");                                                 // one backslash in the text, two in the pattern

// The same pattern in four kinds of string literals
string[] literals = ["\\\\new", @"\\new", """\\new""", $@"\\{"new"}"];
Console.WriteLine($"{literals.Distinct().Count()} pattern, written in {literals.Length} ways: {literals[0]}");

// Escape: for a text that is only known when the program runs
string wanted = "(costs $3)";
Console.WriteLine($"as a pattern: {Regex.IsMatch(text, wanted)}, escaped: {Regex.IsMatch(text, Regex.Escape(wanted))}, by {Regex.Escape(wanted)}");
Console.WriteLine($"and back: {Regex.Unescape(Regex.Escape(wanted))}");

void Show(string pattern) =>
    Console.WriteLine($"{pattern,-16} {string.Join(" ", Regex.Matches(text, pattern).Select(m => $"[{m.Value}]"))}");
