// Money.cs: an amount of money with arithmetic, equality and order
using System.Globalization;

readonly struct Money : IEquatable<Money>, IComparable<Money>
{
    public static readonly Money Zero = default;

    private Money(decimal amount) => Amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);

    public decimal Amount { get; }

    // conversions: decimal -> Money may round, so it is explicit; Money -> decimal is exact
    public static explicit operator Money(decimal amount) => new Money(amount);
    public static implicit operator decimal(Money money) => money.Amount;

    public static Money operator +(Money left, Money right) => new Money(left.Amount + right.Amount);
    public static Money operator -(Money left, Money right) => new Money(left.Amount - right.Amount);
    public static Money operator -(Money value) => new Money(-value.Amount);
    public static Money operator *(Money left, decimal factor) => new Money(left.Amount * factor);
    public static Money operator *(decimal factor, Money right) => right * factor;

    public bool Equals(Money other) => Amount == other.Amount;
    public override bool Equals(object? obj) => obj is Money other && Equals(other);
    public override int GetHashCode() => Amount.GetHashCode();
    public int CompareTo(Money other) => Amount.CompareTo(other.Amount);

    public static bool operator ==(Money left, Money right) => left.Equals(right);
    public static bool operator !=(Money left, Money right) => !left.Equals(right);
    public static bool operator <(Money left, Money right) => left.CompareTo(right) < 0;
    public static bool operator >(Money left, Money right) => left.CompareTo(right) > 0;
    public static bool operator <=(Money left, Money right) => left.CompareTo(right) <= 0;
    public static bool operator >=(Money left, Money right) => left.CompareTo(right) >= 0;

    public static Money Min(Money a, Money b) => a <= b ? a : b;

    public override string ToString() => Amount.ToString("0.00", CultureInfo.InvariantCulture) + " EUR";
}
