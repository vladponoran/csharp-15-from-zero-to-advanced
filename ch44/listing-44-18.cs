// Listing 44.18: replacing, with a text that contains parts of the match
using System.Text.RegularExpressions;

Console.WriteLine(Regex.Replace("too   many    spaces", @"\s+", " "));
Console.WriteLine(Regex.Replace("due 16.04.2027", @"(\d\d)\.(\d\d)\.(\d{4})", "$3-$2-$1"));
Console.WriteLine(Regex.Replace("due 16.04.2027", @"(?<d>\d\d)\.(?<m>\d\d)\.(?<y>\d{4})", "${y}-${m}-${d}"));
Console.WriteLine(Regex.Replace("Dune, Kim", @"\w+", "<$&>"));                    // $& or $0 is the whole match
Console.WriteLine(Regex.Replace("12 EUR", @"(\d+) EUR", "$$$1"));                  // $$ is a dollar sign

// Traps
Console.WriteLine($"group 1 and a zero: {Regex.Replace("shelf 7", @"(\d)", "$10")}, better {Regex.Replace("shelf 7", @"(\d)", "${1}0")}");
Console.WriteLine($"no such group: {Regex.Replace("shelf 7", @"(\d)", "$2 ${nr}")}");
Console.WriteLine($"no escape sequences here: {Regex.Replace("a b", " ", @"\t")}");
string price = "$1";
Console.WriteLine($"a text from outside: {Regex.Replace("costs (?)", @"\((\?)\)", price)}, better {Regex.Replace("costs (?)", @"\((\?)\)", _ => price)}");

// Only the first ones, and nothing to replace
var comma = new Regex(", ");
Console.WriteLine(comma.Replace("Ana, Ion, Mia, Emil", "; ", 2));
string text = "nothing here";
Console.WriteLine($"no match, the same object: {ReferenceEquals(text, comma.Replace(text, "; "))}");
