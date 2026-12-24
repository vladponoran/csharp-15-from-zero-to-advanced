// Listing 11.17: the ! operator and the nullability attributes
using System.Diagnostics.CodeAnalysis;

string[] cities = ["Oslo", "Lima", "Kyiv", "Bern"];

if (TryFindLonger(cities, 3, out string? found))
{
    Console.WriteLine($"TryFindLonger(3): {found}, length {found.Length}");    // no warning: [NotNullWhen(true)]
}
if (!TryFindLonger(cities, 10, out string? none))
{
    Console.WriteLine($"TryFindLonger(10): nothing, none is null: {none is null}");
}

string? setting = null;
EnsureValue(ref setting, "default");
Console.WriteLine($"after EnsureValue: {setting.ToUpper()}");           // no warning: [NotNull]

string trimmed = Clean("  Lima  ");                                      // no warning: [NotNullIfNotNull]
string? stillNull = Clean(null);
Console.WriteLine($"Clean: [{trimmed}], Clean(null) is null: {stillNull is null}");

string? code = cities.Length > 0 ? cities[0] : null;
if (code is null)
{
    Fail("no city");                                // [DoesNotReturn]: the compiler knows execution stops
}
Console.WriteLine($"code.Length = {code.Length}");

Console.WriteLine($"CountLetters(\"Bern\") = {CountLetters("Bern")}");

string? fromSomewhere = FirstOrNull(cities);
Console.WriteLine($"FirstOrNull(cities)!.Length = {fromSomewhere!.Length} (the programmer promises non-null)");

static bool TryFindLonger(string[] items, int minLength, [NotNullWhen(true)] out string? result)
{
    foreach (string item in items)
    {
        if (item.Length > minLength)
        {
            result = item;
            return true;
        }
    }
    result = null;
    return false;
}

static void EnsureValue([NotNull] ref string? value, string fallback)
{
    value ??= fallback;
}

[return: NotNullIfNotNull(nameof(text))]
static string? Clean(string? text) => text?.Trim();

[DoesNotReturn]
static void Fail(string message) => throw new InvalidOperationException(message);

static int CountLetters(string? text)
{
    ArgumentNullException.ThrowIfNull(text);        // its parameter has [NotNull]
    return text.Length;                             // so text is not null here: no warning
}

static string? FirstOrNull(string[] items) => items.Length > 0 ? items[0] : null;
