// Listing 24.9: a generic struct, and Nullable<T> seen as one
using System.Runtime.CompilerServices;

Maybe<int> pages = new(320);
Maybe<int> unknown = default;
Maybe<string> title = new("Walden");

Console.WriteLine($"{pages}, {unknown}, {title}");
Console.WriteLine($"pages or 0: {pages.ValueOr(0)}, unknown or 0: {unknown.ValueOr(0)}");

Console.WriteLine($"Maybe<byte>:   {Unsafe.SizeOf<Maybe<byte>>(),2} bytes");
Console.WriteLine($"Maybe<int>:    {Unsafe.SizeOf<Maybe<int>>(),2} bytes");
Console.WriteLine($"Maybe<long>:   {Unsafe.SizeOf<Maybe<long>>(),2} bytes");
Console.WriteLine($"Maybe<string>: {Unsafe.SizeOf<Maybe<string>>(),2} bytes");

int? year = 1854;                                  // int? is Nullable<int>
Nullable<int> sameYear = 1854;
Console.WriteLine($"int? is Nullable<int>: {typeof(int?) == typeof(Nullable<int>)}, equal: {year == sameYear}");
Console.WriteLine($"int?:  {Unsafe.SizeOf<int?>(),2} bytes, long?: {Unsafe.SizeOf<long?>(),2} bytes");

readonly struct Maybe<T>
{
    private readonly T value;

    public Maybe(T value)
    {
        this.value = value;
        HasValue = true;
    }

    public bool HasValue { get; }

    public T Value => HasValue ? value : throw new InvalidOperationException("No value.");

    public T ValueOr(T fallback) => HasValue ? value : fallback;

    public override string ToString() => HasValue ? $"Maybe({value})" : "Maybe(none)";
}
