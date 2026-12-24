// Listing 44.7: lines in a text
using System.Text.RegularExpressions;

string unix = "Dune\nKim\nEmma", windows = "Dune\r\nKim\r\nEmma", mixed = "Dune\r\nKim\nEmma\rEmil\u2028Nana";

Show(unix, "^.+$", RegexOptions.None);                             // the dot stops at the end of the line
Show(unix, "^.+$", RegexOptions.Multiline);                        // ^ and $ belong to each line
Show(unix, "^.+$", RegexOptions.Singleline);                       // the dot takes the line feed as well
Show(windows, "^.+$", RegexOptions.Multiline);                     // and a \r is an ordinary character
Show(windows, @"^\w+$", RegexOptions.Multiline);                   // so only the last line consists of letters
Show(windows, @"^\w+\r?$", RegexOptions.Multiline);                // the classic repair
Show(windows, @"^\w+$", RegexOptions.Multiline | RegexOptions.AnyNewLine);         // the one of .NET 11
Show(mixed, @"^\w+$", RegexOptions.Multiline | RegexOptions.AnyNewLine);

Console.WriteLine($"$ before the last line break: {Regex.IsMatch("42\r\n", @"^\d+$")}, with AnyNewLine: {Regex.IsMatch("42\r\n", @"^\d+$", RegexOptions.AnyNewLine)}");

static void Show(string text, string pattern, RegexOptions options) =>
    Console.WriteLine($"{pattern,-10} {options,-22} {string.Join(" ", Regex.Matches(text, pattern, options).Select(m => $"[{Visible(m.Value)}]"))}");

static string Visible(string text) => text.Replace("\r", "\\r").Replace("\n", "\\n");
