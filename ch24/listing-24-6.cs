// Listing 24.6: what generic code can do with a value of type T
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Probe<int>.Describe(42);
Probe<string>.Describe("Dune");
Probe<string?>.Describe(null);
Probe<DateOnly>.Describe(new DateOnly(2027, 1, 6));
Probe<double>.Describe(3.5);

Console.WriteLine($"Same(7, 7): {Probe<int>.Same(7, 7)}, Same(\"a\", \"A\"): {Probe<string>.Same("a", "A")}");
Console.WriteLine($"Empty: int {Probe<int>.Empty()}, string {Probe<string>.Empty() ?? "null"}, bool {Probe<bool>.Empty()}");

static class Probe<T>
{
    public static void Describe(T value)
    {
        string text = value?.ToString() ?? "null";        // object members are always available
        string kind = value switch                        // patterns work on a T
        {
            null => "no value",
            int n when n > 0 => "a positive int",
            string s => $"a string of {s.Length} characters",
            _ => "something else",
        };
        Console.WriteLine($"{typeof(T).Name,-8} {text,-12} {kind}");
    }

    public static bool Same(T first, T second) => EqualityComparer<T>.Default.Equals(first, second);

    public static T? Empty() => default;                  // the default value of whatever T is
}
