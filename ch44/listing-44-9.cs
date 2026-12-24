// Listing 44.9: the same text again
using System.Text.RegularExpressions;

string text = "He said that that was the the end. This is it.";
Show(@"(\w+) \1");                                                 // finds more than one would like
Show(@"\b(\w+) \1\b");                                             // two equal words
Show(@"\b(?<word>\w+) \k<word>\b");                                // the same with a name
Show(@"\b(\w)\w*\1\b");                                            // words that end with their first letter

text = """title="Dune" author='Le Guin' note="it's new" broken="no' """;
Show("""(\w+)=(["']).*?\2""");                                     // the quotation mark at the end is the one from the beginning

Console.WriteLine($"capital letters count: {Regex.IsMatch("The the", @"\b(\w+) \1\b")}, unless they are ignored: {Regex.IsMatch("The the", @"\b(\w+) \1\b", RegexOptions.IgnoreCase)}");

void Show(string pattern) =>
    Console.WriteLine($"{pattern,-28} {string.Join(" ", Regex.Matches(text, pattern).Select(m => $"[{m.Value}]"))}");
