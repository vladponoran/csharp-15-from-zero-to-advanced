using System.Numerics;

namespace Library;

public interface IHasKey<TKey> where TKey : notnull, IEquatable<TKey>
{
    TKey Key { get; }
}

public closed record Publication(string Title, int Year, int Pages);

public record Book(string Isbn, string Title, string Author, int Year, int Pages)
    : Publication(Title, Year, Pages), IHasKey<string>
{
    public string Key => Isbn;
    public override string ToString() => $"{Title} ({Year})";
}

public record Magazine(string Issn, int Issue, string Title, int Year, int Pages)
    : Publication(Title, Year, Pages), IHasKey<string>
{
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
