// Exercise 16.3: Money with value equality
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Money a = new Money(12.5m, "eur");
Money b = new Money(12.50m, "EUR");
Money c = new Money(12.5m, "USD");

Console.WriteLine($"a = {a}, b = {b}, c = {c}");
Console.WriteLine($"a.Equals(b): {a.Equals(b)}, a.Equals(c): {a.Equals(c)}");
Console.WriteLine($"hash codes of a and b equal: {a.GetHashCode() == b.GetHashCode()}");
Console.WriteLine($"12.5m.ToString(): {12.5m}, 12.50m.ToString(): {12.50m}, equal: {12.5m == 12.50m}, hashes equal: {12.5m.GetHashCode() == 12.50m.GetHashCode()}");
Console.WriteLine($"a == b: {a == b}, object.Equals(a, b): {object.Equals(a, b)}");

Money[] prices = [c, new Money(3m, "EUR"), b];
Console.WriteLine($"Array.IndexOf(prices, a): {Array.IndexOf(prices, a)}");
Console.WriteLine($"a.Equals(null): {a.Equals(null)}");

try
{
    Money wrong = new Money(1m, "EURO");
}
catch (ArgumentException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

sealed class Money
{
    public Money(decimal amount, string currency)
    {
        ArgumentNullException.ThrowIfNull(currency);
        if (currency.Length != 3)
        {
            throw new ArgumentException("A currency code has three letters.", nameof(currency));
        }
        Amount = amount;
        Currency = currency.ToUpperInvariant();
    }

    public decimal Amount { get; }
    public string Currency { get; }

    public override bool Equals(object? obj) =>
        obj is Money other && Amount == other.Amount && Currency == other.Currency;

    public override int GetHashCode() => HashCode.Combine(Amount, Currency);

    public override string ToString() =>
        $"{Amount:F2} {Currency}";
}
