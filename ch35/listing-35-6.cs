// Listing 35.6: switch expressions that are exhaustive without a discard
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Console.WriteLine($"Level:    {Level(0)} {Level(200)} {Level(255)}");
Console.WriteLine($"Signed:   {Signed(sbyte.MinValue)} {Signed(-5)} {Signed(0)} {Signed(9)}");
Console.WriteLine($"Letter:   {Letter('a')} {Letter('Q')} {Letter('?')} {Letter('é')}");
Console.WriteLine($"Ratio:    {Ratio(0.5)} {Ratio(-1)} {Ratio(double.NaN)} {Ratio(double.PositiveInfinity)}");
Console.WriteLine($"Balance:  {Balance(-0.01m)} {Balance(0m)} {Balance(12m)}");
Console.WriteLine($"Rating:   {Rating(null)} {Rating(2)} {Rating(5)}");
Console.WriteLine($"Name:     {Name("")} {Name("Ana")}");
Console.WriteLine($"Lights:   {Lights(true, false)} {Lights(false, true)}");
Console.WriteLine($"Quadrant: {Quadrant(new(2, 3))} {Quadrant(new(-2, 3))} {Quadrant(new(0, -1))}");
Console.WriteLine($"Kind:     {Kind(42)} {Kind("42")} {Kind(null)}");
Console.WriteLine($"Size:     {Size([])} {Size([1])} {Size([1, 2, 3])}");

// Integers: ranges that leave no gap, from MinValue to MaxValue
static string Level(byte value) => value switch
{
    < 128 => "low",
    >= 128 and < 255 => "high",
    255 => "max",
};
static string Signed(sbyte value) => value switch
{
    sbyte.MinValue => "min",
    < 0 => "negative",
    0 => "zero",
    > 0 => "positive",
};
// char is an integer type too: every code from '\0' to '\uffff'
static string Letter(char c) => c switch
{
    >= 'a' and <= 'z' => "lower",
    >= 'A' and <= 'Z' => "upper",
    < 'A' or (> 'Z' and < 'a') or > 'z' => "other",
};
// Floating point: the ranges, and NaN, which belongs to none of them
static string Ratio(double x) => x switch
{
    < 0 => "negative",
    >= 0 and <= 1 => "ratio",
    > 1 => "large",
    double.NaN => "NaN",
};
static string Balance(decimal amount) => amount switch
{
    < 0 => "owes",
    0 => "even",
    > 0 => "credit",
};
// A nullable value type: the values of int, and null
static string Rating(int? stars) => stars switch
{
    null => "unrated",
    <= 3 => "average",
    > 3 => "good",
};
// A string has no finite set of values, but its Length does
static string Name(string text) => text switch
{
    { Length: 0 } => "empty",
    { Length: > 0 } => text,
};
// A tuple: every combination of its positions
static string Lights(bool red, bool green) => (red, green) switch
{
    (true, _) => "stop",
    (false, true) => "go",
    (false, false) => "wait",
};
// A record: its positions, through Deconstruct, like a tuple
static string Quadrant(Point p) => p switch
{
    (> 0, > 0) => "first",
    (< 0, > 0) => "second",
    (0, _) or (_, 0) => "on an axis",
    (_, < 0) => "below",
};
// object: a type and its negation cover everything that is not null; null covers the rest
static string Kind(object? value) => value switch
{
    int => "int",
    not int and not null => "something else",
    null => "nothing",
};
// An array: its length is never negative, so [] and [_, ..] cover every array
static string Size(int[] items) => items switch
{
    [] => "none",
    [_] => "one",
    { Length: > 1 } => "several",
};

record Point(int X, int Y);
