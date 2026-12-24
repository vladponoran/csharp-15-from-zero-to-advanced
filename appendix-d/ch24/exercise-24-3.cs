// Exercise 24.3: an Optional<T> struct that works for any T
var year = Optional<int>.Of(1965);
var missingYear = Optional<int>.None;
var title = Optional<string>.Of("Dune");
var missingTitle = new Optional<string>();          // same as None

Console.WriteLine($"{year} / {missingYear} / {title} / {missingTitle}");
Console.WriteLine($"HasValue: {year.HasValue}, {missingYear.HasValue}");
Console.WriteLine($"Or:       {year.Or(0)}, {missingYear.Or(0)}, {missingTitle.Or("untitled")}");
Console.WriteLine($"==:       {year == Optional<int>.Of(1965)}, {year == missingYear}, {missingYear == Optional<int>.None}");
Console.WriteLine($"zero:     {Optional<int>.Of(0) == missingYear}");

try
{
    Console.WriteLine(missingTitle.Value);
}
catch (InvalidOperationException e)
{
    Console.WriteLine(e.Message);
}

readonly struct Optional<T> : IEquatable<Optional<T>>
{
    private readonly T value;

    private Optional(T value)
    {
        this.value = value;
        HasValue = true;
    }

    public static Optional<T> None => default;
    public static Optional<T> Of(T value) => new(value);

    public bool HasValue { get; }

    public T Value => HasValue
        ? value
        : throw new InvalidOperationException($"Optional<{typeof(T).Name}> has no value.");

    public T Or(T fallback) => HasValue ? value : fallback;

    public bool Equals(Optional<T> other) =>
        HasValue == other.HasValue
        && (!HasValue || EqualityComparer<T>.Default.Equals(value, other.value));

    public override bool Equals(object? obj) => obj is Optional<T> other && Equals(other);

    public override int GetHashCode() =>
        HasValue ? EqualityComparer<T>.Default.GetHashCode(value!) : 0;

    public static bool operator ==(Optional<T> left, Optional<T> right) => left.Equals(right);
    public static bool operator !=(Optional<T> left, Optional<T> right) => !left.Equals(right);

    public override string ToString() => HasValue ? $"Some({value})" : "None";
}
