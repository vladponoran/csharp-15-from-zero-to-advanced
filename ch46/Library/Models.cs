using System.Numerics;
using System.Text.Json.Serialization;

namespace Library;

public interface IHasKey<TKey> where TKey : notnull, IEquatable<TKey>
{
    TKey Key { get; }
}

// The names in the files are written here, so that a class can be renamed without making the old files unreadable.
[JsonDerivedType(typeof(Book), "book")]
[JsonDerivedType(typeof(Magazine), "magazine")]
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
public closed record Publication(string Title, int Year, int Pages)
{
    public string? Language { get; init; }                                    // null in all the older data
    public DateOnly? Added { get; init; }                                     // new in version 2: a day in the library, without a time
}

public record Book(string Isbn, string Title, string Author, int Year, int Pages)
    : Publication(Title, Year, Pages), IHasKey<string>
{
    [JsonIgnore]
    public string Key => Isbn;
    public override string ToString() => $"{Title} ({Year})";
}

public record Magazine(string Issn, int Issue, string Title, int Year, int Pages)
    : Publication(Title, Year, Pages), IHasKey<string>
{
    [JsonIgnore]
    public string Key => $"{Issn}/{Issue}";
    public override string ToString() => $"{Title} no. {Issue} ({Year})";
}

public record Member(int Id, string Name) : IHasKey<int>
{
    public int Key => Id;
    public override string ToString() => $"#{Id} {Name}";
}

public record Loan(Book Book, Member Member, DateOnly Due)
{
    public override string ToString() => $"{Book.Title} to {Member.Name}, due {Due:yyyy-MM-dd}";
}

public readonly record struct Money(decimal Amount) :
    IAdditionOperators<Money, Money, Money>,
    IAdditiveIdentity<Money, Money>
{
    public static Money AdditiveIdentity => new(0m);
    public static Money operator +(Money left, Money right) => new(left.Amount + right.Amount);
    public override string ToString() => $"EUR {Amount:0.00}";
}

public record Problem(string Message);

public union Result<T>(T, Problem) where T : notnull;
