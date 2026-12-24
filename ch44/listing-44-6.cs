// Listing 44.6: places instead of characters
using System.Text.RegularExpressions;

string text = "cat, concat, category: a cat";
Show("cat");
Show("^cat");                                                      // only at the beginning
Show("cat$");                                                      // only at the end
Show(@"\bcat\b");                                                  // only as a whole word
Show(@"\bcat");                                                    // words that begin with it
Show(@"\Bcat");                                                    // not at the beginning of a word
Show(@"\b");                                                       // a place has no characters

// Is the whole text a number?
foreach (string input in new[] { "42", "42 pages", "no. 42", "42\n", "" })
{
    Console.WriteLine($"{input.Replace("\n", "\\n"),-10} \\d+: {Regex.IsMatch(input, @"\d+"),-5}  ^\\d+$: {Regex.IsMatch(input, @"^\d+$"),-5}  "
        + $"^\\d+\\z: {Regex.IsMatch(input, @"^\d+\z"),-5}  ^\\d*\\z: {Regex.IsMatch(input, @"^\d*\z")}");
}

void Show(string pattern) =>
    Console.WriteLine($"{pattern,-10} at {string.Join(", ", Regex.Matches(text, pattern).Select(m => m.Index))}");
