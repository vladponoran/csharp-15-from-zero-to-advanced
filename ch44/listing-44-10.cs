// Listing 44.10: looking ahead and looking back
using System.Text.RegularExpressions;

string text = "Dune costs 12 EUR, Kim 9 USD, Emma 15 EUR; order 77";
Show(@"\d+(?= EUR)");                                              // followed by EUR, which is not part of the match
Show(@"\d+(?! EUR)");                                              // not followed by it: and the 1 of 12 is not
Show(@"\b\d+\b(?! EUR)");                                          // whole numbers only
Show(@"(?<=order )\d+");                                           // after this word
Show(@"(?<!order )\b\d+");                                         // not after this word
Show(@"\w+(?=[^;]*;)");                                            // words with a semicolon somewhere after them

// Places between digits, from which groups of three lead to the end
Console.WriteLine(Regex.Replace("1234567", @"(?<=\d)(?=(?:\d{3})+$)", ","));

// Several conditions for the same text
foreach (string code in new[] { "abc123", "abcdef", "ab1", "abc 123" })
{
    Console.WriteLine($"{code,-8} {Regex.IsMatch(code, @"^(?=.*\d)(?=.*[a-z])\w{6,}\z")}");
}

void Show(string pattern) =>
    Console.WriteLine($"{pattern,-20} {string.Join(" ", Regex.Matches(text, pattern).Select(m => $"[{m.Value}]"))}");
