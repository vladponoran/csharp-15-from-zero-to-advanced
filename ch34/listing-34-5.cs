// Listing 34.5: logical patterns: not, and, or, parentheses, and the variables they allow
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// Precedence: not binds tightest, then and, then or; parentheses change the grouping
foreach (char c in "aeXz7")
{
    bool vowel = c is 'a' or 'e' or 'i' or 'o' or 'u';
    bool lowerConsonant = c is >= 'a' and <= 'z' and not ('a' or 'e' or 'i' or 'o' or 'u');
    bool notAOrE = c is not ('a' or 'e');
    Console.WriteLine($"{c}: vowel {vowel,-5} lower consonant {lowerConsonant,-5} not (a or e) {notAOrE}");
}

// The classic slip: 'not' applies only to the pattern right after it
char letter = 'b';
#pragma warning disable CS9336            // the compiler warns about this pattern; the warning is silenced to show what it does
Console.WriteLine($"'b' is not 'a' or 'b': {letter is not 'a' or 'b'}  (means (not 'a') or 'b')");
#pragma warning restore CS9336
Console.WriteLine($"'b' is not ('a' or 'b'): {letter is not ('a' or 'b')}");

// The input is evaluated once; with || it would be evaluated for each comparison
int calls = 0;
int Next() { calls++; return 2; }
bool viaPattern = Next() is 1 or 2 or 3;
Console.WriteLine($"pattern: {viaPattern}, calls: {calls}");
calls = 0;
bool viaOperators = Next() == 1 || Next() == 2 || Next() == 3;
Console.WriteLine($"operators: {viaOperators}, calls: {calls}");

// and may declare variables in both of its sides
object item = 4.5;
if (item is IComparable comparable and IFormattable formattable)
{
    Console.WriteLine($"comparable: {comparable.CompareTo(4.0)}, formatted: {formattable.ToString("0.00", null)}");
}

// or cannot declare variables, but it can test several types; the value is then reached in another way
foreach (object number in (object[])[7, 7L, 7.0f, "7"])
{
    string kind = number is int or long ? "an integer" : number is float or double ? "floating point" : "not a number";
    Console.WriteLine($"{number,-2} ({number.GetType().Name}): {kind}");
}

// A negated declaration pattern at the top level: the variable is assigned where the test failed
Console.WriteLine(Describe("Dune"));
Console.WriteLine(Describe(42));

static string Describe(object value)
{
    if (value is not string text)
    {
        return $"not a string: {value}";
    }
    return $"a string of {text.Length} characters";     // text is definitely assigned here
}
