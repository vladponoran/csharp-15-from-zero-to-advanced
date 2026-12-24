// Listing 29.23: static lambdas: what they may use, and what they guarantee
int[] years = [1813, 1965, 1974, 1815];

Func<int, bool> modern = static y => y >= Limits.Modern;       // a const: allowed
Func<int, string> label = static y => $"{y} ({Limits.Label})"; // a static property: allowed
Func<int, int> roundDown = static y => Decade(y);              // a static method: allowed
Func<int, bool> nameOnly = static y => nameof(years).Length == 5;  // nameof does not read the variable

Console.WriteLine($"modern(1965): {modern(1965)}, label(1813): {label(1813)}, roundDown(1974): {roundDown(1974)}, nameOnly: {nameOnly(0)}");

Limits.Label = "checked";                                      // static state can still change
Console.WriteLine($"label(1813) now: {label(1813)}");

// A static lambda is a promise to the reader and to the compiler: no closure, ever.
Func<int, bool> a = static y => y > 1900;
Func<int, bool> b = y => y > 1900;
Console.WriteLine($"static: Target {a.Target?.GetType().Name}; non-static, no capture: Target {b.Target?.GetType().Name}");

static int Decade(int year) => year / 10 * 10;

static class Limits
{
    public const int Modern = 1900;
    public static string Label { get; set; } = "unchecked";
}
