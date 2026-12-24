// Listing 44.8: one or the other, and groups
using System.Text.RegularExpressions;

string text = "The cat sat on the catalog. A dog, a hotdog, a dogma.";
Show("cat|dog");
Show(@"\bcat|dog\b");                                              // (\bcat) or (dog\b)
Show(@"\b(?:cat|dog)\b");                                          // the group ends the confusion
Show("cat|catalog");                                               // the first alternative that fits, not the longest
Show("catalog|cat");
Show("cat(?:alog)?");
Show(@"[Tt]he (?:\w+ )?cat");                                      // an optional word

// A group with a pair of parentheses remembers what it has found
Match m = Regex.Match("due 2027-04-16", @"(\d+)-(\d+)-(\d+)");
Console.WriteLine($"whole match {m.Value}, year {m.Groups[1].Value}, month {m.Groups[2].Value}, day {m.Groups[3].Value}");

// With names, the order no longer matters to the rest of the program
m = Regex.Match("due 16.04.2027", @"(?<day>\d+)\.(?<month>\d+)\.(?<year>\d+)");
Console.WriteLine($"whole match {m.Value}, year {m.Groups["year"].Value}, month {m.Groups["month"].Value}, day {m.Groups["day"].Value}");

void Show(string pattern) =>
    Console.WriteLine($"{pattern,-20} {string.Join(" ", Regex.Matches(text, pattern).Select(m => $"[{m.Value}]"))}");
