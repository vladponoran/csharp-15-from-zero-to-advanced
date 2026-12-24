// Listing 31.7: query syntax works with any type that has the right methods, not only with sequences
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Maybe<int> age = Parse("42");
Maybe<int> broken = Parse("forty-two");

// from ... where ... select on a type that is not a sequence: the compiler only looks for methods
Maybe<string> adult = from a in age where a >= 18 select $"adult, {a} years";
Maybe<string> fromBroken = from a in broken where a >= 18 select $"adult, {a} years";
Maybe<string> child = from a in age where a < 18 select "child";
Console.WriteLine($"{adult} | {fromBroken} | {child}");

// Two from clauses become SelectMany: both values must be present
Maybe<double> ratio = from width in Parse("16") from height in Parse("9") select (double)width / height;
Maybe<double> noRatio = from width in Parse("16") from height in Parse("") select (double)width / height;
Console.WriteLine($"{ratio:0.000} | {noRatio}");

static Maybe<int> Parse(string text) =>
    int.TryParse(text, CultureInfo.InvariantCulture, out int value) ? Maybe<int>.Some(value) : Maybe<int>.None;

// A value that may be missing. It is not an IEnumerable<T>; it only has the methods that queries need.
readonly struct Maybe<T> : IFormattable
{
    private readonly T value;
    private Maybe(T value) { this.value = value; HasValue = true; }

    public bool HasValue { get; }
    public static Maybe<T> Some(T value) => new(value);
    public static Maybe<T> None => default;

    public Maybe<T> Where(Func<T, bool> predicate)
    {
        Console.Write("[Where] ");
        return HasValue && predicate(value) ? this : None;
    }

    public Maybe<TResult> Select<TResult>(Func<T, TResult> selector)
    {
        Console.Write("[Select] ");
        return HasValue ? Maybe<TResult>.Some(selector(value)) : Maybe<TResult>.None;
    }

    public Maybe<TResult> SelectMany<TMiddle, TResult>(Func<T, Maybe<TMiddle>> next, Func<T, TMiddle, TResult> combine)
    {
        Console.Write("[SelectMany] ");
        if (!HasValue)
        {
            return Maybe<TResult>.None;
        }
        Maybe<TMiddle> other = next(value);
        return other.HasValue ? Maybe<TResult>.Some(combine(value, other.value)) : Maybe<TResult>.None;
    }

    public string ToString(string? format, IFormatProvider? provider) =>
        HasValue ? (value is IFormattable f ? f.ToString(format, provider) : $"{value}") : "none";

    public override string ToString() => HasValue ? $"{value}" : "none";
}
