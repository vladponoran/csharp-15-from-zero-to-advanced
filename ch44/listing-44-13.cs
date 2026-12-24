// Listing 44.13: letters beyond a to z
using System.Text;
using System.Text.RegularExpressions;

Console.OutputEncoding = Encoding.UTF8;

string text = "Ștefan, Zoë și O'Hara: 3 cafés";
Show(text, "[A-Za-z]+");                                           // tears the names apart
Show(text, @"\w+");
Show(text, @"\p{L}+");                                             // letters only, no digits
Show(text, @"\p{Lu}\p{L}*(?:['-]\p{L}+)*");                        // a name: a capital letter, then letters, perhaps with ' or -

// The same word, written with a separate accent
string two = "cafe\u0301";
Console.WriteLine($"{two.Length} chars, letters only: {Regex.IsMatch(two, @"^\p{L}+$")}, as a word: {Regex.IsMatch(two, @"^\w+$")}, "
    + $"with marks: {Regex.IsMatch(two, @"^(?:\p{L}\p{M}*)+$")}, normalized: {Regex.IsMatch(two.Normalize(), @"^\p{L}+$")}");
Console.WriteLine($"finds 'café': {Regex.IsMatch(two, "caf\u00E9")}, normalized: {Regex.IsMatch(two.Normalize(), "caf\u00E9")}");

// A character outside the first 65,536 consists of two chars, and the pattern sees both
string smile = "\U0001F600";
Console.WriteLine($"one dot: {Regex.IsMatch(smile, "^.$")}, two dots: {Regex.IsMatch(smile, "^..$")}, as a pair: {Regex.IsMatch(smile, @"^\p{Cs}{2}$")}");

// Digits of other scripts
string three = "\u0663";
Console.WriteLine($@"\d: {Regex.IsMatch(three, @"^\d$")}, [0-9]: {Regex.IsMatch(three, "^[0-9]$")}, int.TryParse: {int.TryParse(three, out _)}");

static void Show(string text, string pattern) =>
    Console.WriteLine($"{pattern,-28} {string.Join(" ", Regex.Matches(text, pattern).Select(m => $"[{m.Value}]"))}");
