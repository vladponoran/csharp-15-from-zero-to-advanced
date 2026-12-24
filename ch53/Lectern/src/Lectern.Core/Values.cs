using System.Globalization;

namespace Lectern;

// The number on the label inside of a copy, and the number on a member's card. Both are an int, and they must never be mixed up.
public readonly record struct CopyId(int Value)
{
    public override string ToString() => $"#{Value}";
}

public readonly record struct MemberId(int Value)
{
    public override string ToString() => $"M{Value}";
}

// An amount in euros: never negative, never more than two decimals.
public readonly record struct Money
{
    public Money(decimal amount)
    {
        if (amount < 0 || amount != decimal.Round(amount, 2))
        {
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "an amount of money is not negative and has at most two decimals");
        }
        Amount = decimal.Abs(amount);                                           // 2.40m - 2.4m is a zero with a minus sign
    }

    public decimal Amount { get; }

    public static Money Zero => default;

    public static Money operator +(Money left, Money right) => new(left.Amount + right.Amount);
    public static Money operator -(Money left, Money right) => new(left.Amount - right.Amount);
    public static bool operator >(Money left, Money right) => left.Amount > right.Amount;
    public static bool operator <(Money left, Money right) => left.Amount < right.Amount;

    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"EUR {Amount:0.00}");
}
