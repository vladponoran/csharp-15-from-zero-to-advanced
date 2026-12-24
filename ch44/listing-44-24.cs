// Listing 44.24: parentheses inside parentheses
using System.Text.RegularExpressions;

const string Text = "f(a, g(b)) + h(c)";
Show(@"\w\(.*\)");                                                 // greedy: too much
Show(@"\w\(.*?\)");                                                // lazy: too little
Show(@"\w\([^()]*\)");                                             // only those without others inside

// A balancing group: open is put on a stack at each (, and taken away again at each )
var balanced = new Regex("""
    \w \(
      (?: [^()] | (?<open> \( ) | (?<-open> \) ) )*
      (?(open) (?!) )               # is an open one left? Then this is no match
    \)
    """, RegexOptions.IgnorePatternWhitespace);
Console.WriteLine($"balanced      {string.Join(" ", balanced.Matches(Text).Select(m => $"[{m.Value}]"))}");

// The same question without a pattern
Console.WriteLine($"with a loop   {End(Text, 1)}: {Text[..End(Text, 1)]}");

void Show(string pattern) => Console.WriteLine($"{pattern,-13} {string.Join(" ", Regex.Matches(Text, pattern).Select(m => $"[{m.Value}]"))}");

// The position after the parenthesis that closes the one at start
static int End(string text, int start)
{
    int depth = 0;
    for (int i = start; i < text.Length; i++)
    {
        depth += text[i] switch { '(' => 1, ')' => -1, _ => 0 };
        if (depth == 0)
        {
            return i + 1;
        }
    }
    return -1;
}
