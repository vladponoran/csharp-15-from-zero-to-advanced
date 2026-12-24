// Listing 44.3: one character out of a class
using System.Text.RegularExpressions;

string text = "Room B-12, 3rd floor: call_me at 9:30";

Show("[aeiou]");                                                   // one of these
Show("[0-9]");                                                     // one of a range
Show("[A-Z][^a-z]");                                               // a capital letter, then anything but a small letter
Show(@"\d\d");                                                     // a digit, twice
Show(@"\w\W\w");                                                   // word character, other character, word character
Show(@"[\d:,-]");                                                  // classes inside a class; the hyphen at the end is a hyphen
Show("[a-z-[aeiou]]l");                                            // a range without some of its members

// Which characters belong to a class?
const string Candidates = "a Z 5 _ - \u0219 \u0663 \u00A0 [ ^";     // with a Romanian s, an Arabic three and a no-break space
foreach (string pattern in new[] { @"\d", "[0-9]", @"\w", "[A-Za-z0-9_]", @"\s", @"\p{L}", @"\p{Lu}", "[A-z]", "." })
{
    IEnumerable<string> members = Candidates.Split(' ').Append(" ").Where(c => Regex.IsMatch(c, pattern)).Select(Name);
    Console.WriteLine($"{pattern,-14} {string.Join(" ", members)}");
}

void Show(string pattern) =>
    Console.WriteLine($"{pattern,-14} {string.Join(" ", Regex.Matches(text, pattern).Select(m => $"[{m.Value}]"))}");

static string Name(string c) => c == " " ? "space" : c[0] < 128 ? c : $"U+{(int)c[0]:X4}";
