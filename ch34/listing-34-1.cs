// Listing 34.1: type patterns and declaration patterns
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

object?[] items = [42, "Dune", 3.5, 7L, null, new int[] { 1, 2 }, DayOfWeek.Friday];

// A type pattern tests the run-time type; a declaration pattern also names the converted value
foreach (object? item in items)
{
    string description = item switch
    {
        int n => $"int {n}, doubled {n * 2}",
        string s => $"string of {s.Length} characters",
        double or float => "a floating-point number",
        long => "a long",
        int[] numbers => $"an array of {numbers.Length} ints",
        Enum e => $"an enum value, {e.GetType().Name}.{e}",
        null => "null",
        _ => "something else",
    };
    Console.WriteLine($"{item ?? "null",-14} {description}");
}

// null never matches a type pattern, even the static type of the variable; var matches everything
string? missing = null;
Console.WriteLine($"missing is string: {missing is string}, missing is var v: {missing is var v}, v is null: {v is null}");

// A nullable value type: the pattern names the underlying type, and the variable is not nullable
int? stock = 12, unknown = null;
if (stock is int count)
{
    Console.WriteLine($"stock: {count + 1} after one more arrives ({count.GetType().Name})");
}
Console.WriteLine($"unknown is int: {unknown is int}");

// A type parameter: the test happens at run time, on the actual type argument
Console.WriteLine($"{Kind(5)}, {Kind("five")}, {Kind<string?>(null)}, {Kind(5.0)}, {Kind<object>(5)}");

// is, as and a cast: three ways to ask the same question
object boxed = "Emma";
string? viaAs = boxed as string;
if (boxed is string viaPattern && viaAs is not null)
{
    Console.WriteLine($"as: {viaAs}, pattern: {viaPattern}, cast: {(string)boxed}, same object: {ReferenceEquals(viaAs, viaPattern)}");
}

static string Kind<T>(T value) => value switch
{
    int i => $"int {i}",
    string s => $"string \"{s}\"",
    null => $"null {typeof(T).Name}",
    _ => $"other {value.GetType().Name}",
};
